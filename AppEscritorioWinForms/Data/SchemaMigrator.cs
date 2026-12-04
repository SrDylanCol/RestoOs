using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;

namespace RestoOS.Data
{
    /// <summary>
    /// Versionado del esquema. El script base (Database/RestoOS_SQLServer.sql) es la versión 0 y no se modifica:
    /// cada cambio posterior es un archivo Database/Migrations/NNNN_descripcion.sql, embebido en la aplicación.
    ///
    /// Al arrancar se aplican, en orden, las migraciones que la base todavía no tiene. Cada una corre en su propia
    /// transacción y queda registrada en dbo.SchemaVersion. Un bloqueo de aplicación (sp_getapplock) evita que dos
    /// PCs migren la misma base a la vez. Si la base tiene migraciones que esta instalación no conoce, la app no
    /// arranca: esa PC tiene una versión vieja de RestoOS.
    /// </summary>
    public static class SchemaMigrator
    {
        public sealed class Migration
        {
            public int Version { get; }
            public string Name { get; }
            public string ResourceName { get; }

            public Migration(int version, string name, string resourceName)
            {
                Version = version; Name = name; ResourceName = resourceName;
            }

            public override string ToString() => Version.ToString("0000") + "_" + Name;
        }

        /// <summary>Prefijo de los recursos embebidos (ver RestoOS.csproj).</summary>
        public const string ResourcePrefix = "Migrations.";

        private const string LockName = "RestoOS.SchemaMigrations";
        private const int LockTimeoutMs = 60000;

        private static readonly Regex FileNamePattern = new Regex(@"^(\d{4})_([A-Za-z0-9_]+)\.sql$", RegexOptions.CultureInvariant);

        private const string CreateVersionTable = @"
IF OBJECT_ID(N'dbo.SchemaVersion', N'U') IS NULL
    CREATE TABLE dbo.SchemaVersion (
        Version    INT           NOT NULL CONSTRAINT PK_SchemaVersion PRIMARY KEY,
        Nombre     NVARCHAR(200) NOT NULL,
        AplicadaEn DATETIME2(0)  NOT NULL CONSTRAINT DF_SchemaVersion_AplicadaEn DEFAULT (SYSDATETIME())
    );";

        /// <summary>
        /// Encuentra las migraciones entre los nombres de recursos y las ordena por versión.
        /// Falla si un archivo no sigue el formato NNNN_descripcion.sql o si dos comparten número.
        /// </summary>
        public static List<Migration> Discover(IEnumerable<string> resourceNames)
        {
            var list = new List<Migration>();
            foreach (string resource in resourceNames.Where(r => r.StartsWith(ResourcePrefix, StringComparison.Ordinal)))
            {
                string file = resource.Substring(ResourcePrefix.Length);
                Match m = FileNamePattern.Match(file);
                if (!m.Success)
                    throw new InvalidOperationException("La migración \"" + file + "\" no sigue el formato NNNN_descripcion.sql.");
                int version = int.Parse(m.Groups[1].Value);
                if (version <= 0)
                    throw new InvalidOperationException("La migración \"" + file + "\" debe empezar en 0001.");
                list.Add(new Migration(version, m.Groups[2].Value, resource));
            }

            var duplicate = list.GroupBy(x => x.Version).FirstOrDefault(g => g.Count() > 1);
            if (duplicate != null)
                throw new InvalidOperationException("Hay dos migraciones con el número " + duplicate.Key.ToString("0000") + ": " +
                                                    string.Join(", ", duplicate.Select(x => x.ToString())) + ".");

            return list.OrderBy(x => x.Version).ToList();
        }

        /// <summary>
        /// Decide qué migraciones faltan. Falla si la base tiene versiones que la aplicación no conoce.
        /// </summary>
        public static List<Migration> Pending(IReadOnlyCollection<Migration> known, IReadOnlyCollection<int> applied)
        {
            var knownVersions = new HashSet<int>(known.Select(x => x.Version));
            var unknown = applied.Where(v => !knownVersions.Contains(v)).OrderBy(v => v).ToList();
            if (unknown.Count > 0)
                throw new InvalidOperationException(
                    "La base de datos tiene la migración " + unknown.Last().ToString("0000") +
                    ", que esta instalación de RestoOS no conoce. Actualiza RestoOS en esta PC.");

            var appliedSet = new HashSet<int>(applied);
            return known.Where(x => !appliedSet.Contains(x.Version)).OrderBy(x => x.Version).ToList();
        }

        /// <summary>Aplica las migraciones pendientes sobre la conexión abierta (base RestoOS).</summary>
        public static void Apply(SqlConnection cn, Assembly assembly)
        {
            var known = Discover(assembly.GetManifestResourceNames());

            using (var cmd = new SqlCommand(CreateVersionTable, cn))
                cmd.ExecuteNonQuery();

            // Lectura sin bloqueo: en el arranque normal no falta nada y no se espera a nadie.
            // ApplyOne vuelve a comprobar con el bloqueo tomado, por si otra PC migró mientras tanto.
            foreach (var migration in Pending(known, ReadApplied(cn, null)))
                ApplyOne(cn, migration);
        }

        private static void ApplyOne(SqlConnection cn, Migration migration)
        {
            string script = Db.ReadResource(migration.ResourceName);
            using (var tx = cn.BeginTransaction())
            {
                try
                {
                    AcquireLock(cn, tx);
                    if (ReadApplied(cn, tx).Contains(migration.Version))
                    {
                        tx.Commit();
                        return;
                    }

                    foreach (string batch in Db.SplitBatches(script))
                        using (var cmd = new SqlCommand(batch, cn, tx) { CommandTimeout = 600 })
                            cmd.ExecuteNonQuery();

                    using (var cmd = Db.Cmd(cn, tx, "INSERT INTO dbo.SchemaVersion (Version, Nombre) VALUES (@v, @n)",
                                            "@v", migration.Version, "@n", migration.Name))
                        cmd.ExecuteNonQuery();

                    tx.Commit();
                }
                catch (Exception ex)
                {
                    TryRollback(tx);
                    throw new InvalidOperationException("Falló la migración " + migration + ": " + ex.Message, ex);
                }
            }
        }

        private static List<int> ReadApplied(SqlConnection cn, SqlTransaction tx)
        {
            var versions = new List<int>();
            using (var cmd = new SqlCommand("SELECT Version FROM dbo.SchemaVersion", cn, tx))
            using (var rd = cmd.ExecuteReader())
                while (rd.Read()) versions.Add(rd.GetInt32(0));
            return versions;
        }

        /// <summary>Bloqueo exclusivo ligado a la transacción: se libera solo al confirmar o deshacer.</summary>
        private static void AcquireLock(SqlConnection cn, SqlTransaction tx)
        {
            const string sql = @"DECLARE @r INT;
EXEC @r = sp_getapplock @Resource = @name, @LockMode = 'Exclusive', @LockOwner = 'Transaction', @LockTimeout = @timeout;
SELECT @r;";
            using (var cmd = Db.Cmd(cn, tx, sql, "@name", LockName, "@timeout", LockTimeoutMs))
            {
                cmd.CommandTimeout = LockTimeoutMs / 1000 + 30;
                int result = Convert.ToInt32(cmd.ExecuteScalar());
                if (result < 0)
                    throw new InvalidOperationException("Otra PC está actualizando la base de datos. Espera un momento y reintenta.");
            }
        }

        private static void TryRollback(SqlTransaction tx)
        {
            try { tx.Rollback(); }
            catch (InvalidOperationException) { } // SQL Server ya deshizo la transacción.
        }
    }
}
