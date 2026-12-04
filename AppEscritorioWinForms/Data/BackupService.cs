using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Security;
using System.Text;
using System.Text.Json;

namespace RestoOS.Data
{
    /// <summary>Configuración del respaldo automático de esta PC (%LocalAppData%\RestoOS\backup-config.json).</summary>
    public class BackupConfig
    {
        public bool Enabled { get; set; }
        /// <summary>Hora diaria en formato HH:mm.</summary>
        public string DailyTime { get; set; } = "03:00";
        /// <summary>Cantidad de archivos .bak que se conservan (los más viejos se borran).</summary>
        public int RetentionCount { get; set; } = 14;
        /// <summary>Días sin respaldo a partir de los cuales Configuración muestra la alerta.</summary>
        public int AlertDays { get; set; } = 2;
        /// <summary>Carpeta de los respaldos (vacío = %LocalAppData%\RestoOS\backups).</summary>
        public string Folder { get; set; }
    }

    public class BackupResult
    {
        public bool Ok { get; set; }
        /// <summary>Ruta del .bak creado (o el nombre, si quedó en la carpeta de respaldos del servidor).</summary>
        public string Path { get; set; }
        /// <summary>true si el servicio de SQL Server no pudo escribir en la carpeta de la app y usó la suya.</summary>
        public bool InServerFolder { get; set; }
        public long Bytes { get; set; }
        public List<string> Purged { get; } = new List<string>();
        public string Error { get; set; }
    }

    public class BackupStatus
    {
        public DateTime? LastBackupDate { get; set; }
        public string LastFileName { get; set; }
        public int LocalCount { get; set; }
        public bool IsOverdue { get; set; }
        public bool IsLocalServer { get; set; }
        public bool TaskInstalled { get; set; }
        public int DaysSinceLast => LastBackupDate.HasValue ? (int)Math.Floor((DateTime.Now - LastBackupDate.Value).TotalDays) : -1;
    }

    /// <summary>
    /// Respaldos de la base: manual (Configuración), automático diario con el Programador de tareas de Windows
    /// (la tarea ejecuta <c>RestoOS.exe --backup</c>), retención de los últimos N archivos, registro en backup.log
    /// y alerta cuando pasan días sin respaldo. El respaldo lo escribe el servicio de SQL Server, por eso la
    /// programación se hace en la PC servidor. Guía de restauración: Database/RESTAURAR_BACKUP.md.
    /// Requisitos en un servidor con SQL Server Express (#32 / #36):
    /// - el login de la app necesita el rol db_backupoperator en RestoOS para poder hacer BACKUP DATABASE;
    /// - la carpeta de respaldos debe permitir escribir al servicio de SQL Server (NT SERVICE\MSSQL$SQLEXPRESS) y
    ///   escribir y borrar al usuario de Windows (para la retención). El instalador puede crearla, por ejemplo
    ///   C:\ProgramData\RestoOS\backups, y pasarla con --install-backup --folder.
    /// </summary>
    public static class BackupService
    {
        public const string TaskName = "RestoOS_BackupDiario";
        private const string FilePrefix = "RestoOS_";

        public static string DefaultFolder => Path.Combine(LocalSettings.AppDataDir, "backups");
        private static string ConfigFile => Path.Combine(LocalSettings.AppDataDir, "backup-config.json");
        public static string LogFile => Path.Combine(DefaultFolder, "backup.log");

        // ===================== Configuración =====================

        public static BackupConfig LoadConfig()
        {
            BackupConfig cfg = null;
            try
            {
                if (File.Exists(ConfigFile)) cfg = JsonSerializer.Deserialize<BackupConfig>(File.ReadAllText(ConfigFile));
            }
            catch { }
            cfg = cfg ?? new BackupConfig();
            if (!TryParseTime(cfg.DailyTime, out _)) cfg.DailyTime = "03:00";
            cfg.RetentionCount = Math.Max(1, cfg.RetentionCount);
            cfg.AlertDays = Math.Max(1, cfg.AlertDays);
            return cfg;
        }

        public static void SaveConfig(BackupConfig cfg)
        {
            Directory.CreateDirectory(LocalSettings.AppDataDir);
            File.WriteAllText(ConfigFile, JsonSerializer.Serialize(cfg, new JsonSerializerOptions { WriteIndented = true }));
        }

        public static string FolderOf(BackupConfig cfg) => string.IsNullOrWhiteSpace(cfg?.Folder) ? DefaultFolder : cfg.Folder.Trim();

        /// <summary>Acepta "3:00" o "03:00" (24 h).</summary>
        public static bool TryParseTime(string text, out TimeSpan time) =>
            TimeSpan.TryParseExact((text ?? string.Empty).Trim(), new[] { @"h\:mm", @"hh\:mm" }, CultureInfo.InvariantCulture, out time)
            && time >= TimeSpan.Zero && time < TimeSpan.FromDays(1);

        // ===================== Servidor local o remoto =====================

        /// <summary>
        /// true si SQL Server corre en esta PC ((localdb), ".", "(local)", localhost, 127.0.0.1 o el nombre del equipo).
        /// Si es false, esta PC es una caja cliente y el respaldo automático se configura en la PC servidor.
        /// </summary>
        public static bool IsLocalSqlServer()
        {
            string host = (Db.ServerName ?? string.Empty).Trim();
            foreach (var prefix in new[] { "tcp:", "np:", "lpc:", "admin:" })
                if (host.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)) host = host.Substring(prefix.Length);
            int cut = host.IndexOfAny(new[] { '\\', ',' });
            if (cut >= 0) host = host.Substring(0, cut);
            host = host.Trim();

            if (host.Length == 0
                || host == "."
                || host.Equals("(localdb)", StringComparison.OrdinalIgnoreCase)
                || host.Equals("(local)", StringComparison.OrdinalIgnoreCase)
                || host.Equals("localhost", StringComparison.OrdinalIgnoreCase)
                || host == "127.0.0.1" || host == "::1"
                || host.Equals(Environment.MachineName, StringComparison.OrdinalIgnoreCase))
                return true;

            // La PC servidor también puede apuntar a sí misma por su IP de la red local (192.168.x.x).
            try
            {
                if (IPAddress.TryParse(host, out var ip))
                    return Dns.GetHostAddresses(Dns.GetHostName()).Any(a => a.Equals(ip));
            }
            catch { }
            return false;
        }

        // ===================== Respaldo =====================

        /// <summary>
        /// Crea un respaldo completo (RestoOS_aaaaMMdd_HHmmss.bak), aplica la retención y lo anota en backup.log.
        /// Nunca muestra ventanas: lo usan tanto Configuración como la tarea programada.
        /// </summary>
        public static BackupResult RunBackup(int? retentionOverride = null)
        {
            var cfg = LoadConfig();
            int keep = Math.Max(1, retentionOverride ?? cfg.RetentionCount);
            string folder = FolderOf(cfg);
            string fileName = FilePrefix + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".bak";
            var result = new BackupResult { Path = Path.Combine(folder, fileName) };

            try
            {
                Directory.CreateDirectory(folder);
                Backup(result.Path);
            }
            catch (Exception first)
            {
                // SQL Server Express corre con su propia cuenta de servicio y puede no tener permiso en la carpeta
                // del usuario: entonces se usa la carpeta de respaldos por defecto del servidor (ruta relativa).
                try
                {
                    Backup(fileName);
                    result.InServerFolder = true;
                    result.Path = ServerPathOf(fileName) ?? fileName;
                }
                catch (Exception second)
                {
                    result.Ok = false;
                    result.Error = first.Message + (second.Message != first.Message ? " / " + second.Message : string.Empty);
                    Log("ERROR  " + result.Error);
                    return result;
                }
            }

            result.Ok = true;
            try { if (File.Exists(result.Path)) result.Bytes = new FileInfo(result.Path).Length; } catch { }

            // La retención borra archivos de esta PC: solo tiene sentido si el servidor también es esta PC
            // (desde una caja cliente la ruta que devuelve SQL Server es de la otra máquina).
            string dir = null;
            try { dir = Path.GetDirectoryName(result.Path); } catch { }
            if (!string.IsNullOrEmpty(dir) && IsLocalSqlServer()) result.Purged.AddRange(ApplyRetention(dir, keep));

            Log("OK     " + result.Path + (result.Bytes > 0 ? "  " + (result.Bytes / 1024) + " KB" : string.Empty) +
                (result.Purged.Count > 0 ? "  purgados: " + string.Join(", ", result.Purged) : string.Empty));
            return result;
        }

        private static void Backup(string path)
        {
            using (var cn = Db.Open())
            {
                // COMPRESSION solo existe en Standard/Enterprise; Express y LocalDB (EngineEdition 4) la rechazan.
                int edition = Convert.ToInt32(Db.Cmd(cn, null, "SELECT CONVERT(INT, SERVERPROPERTY('EngineEdition'))").ExecuteScalar());
                string options = edition == 2 || edition == 3 ? "INIT, COMPRESSION" : "INIT";
                using (var cmd = Db.Cmd(cn, null, "BACKUP DATABASE [" + Db.DatabaseName + "] TO DISK = @f WITH " + options + ", NAME = N'RestoOS'",
                                        "@f", path))
                {
                    cmd.CommandTimeout = 600;
                    cmd.ExecuteNonQuery();
                }
            }
        }

        /// <summary>Ruta completa con la que SQL Server guardó un respaldo hecho con nombre relativo.</summary>
        private static string ServerPathOf(string fileName)
        {
            try
            {
                object path = Db.Scalar(@"SELECT TOP (1) bmf.physical_device_name
                                          FROM msdb.dbo.backupset bs
                                          JOIN msdb.dbo.backupmediafamily bmf ON bmf.media_set_id = bs.media_set_id
                                          WHERE bs.database_name = @db AND bmf.physical_device_name LIKE @f
                                          ORDER BY bs.backup_finish_date DESC",
                    "@db", Db.DatabaseName, "@f", "%" + fileName);
                return path == null ? null : Convert.ToString(path);
            }
            catch { return null; }
        }

        /// <summary>Deja solo los <paramref name="keepCount"/> respaldos más nuevos de la carpeta. Devuelve los borrados.</summary>
        public static List<string> ApplyRetention(string folder, int keepCount)
        {
            var purged = new List<string>();
            try
            {
                if (!Directory.Exists(folder)) return purged;
                var old = new DirectoryInfo(folder).GetFiles(FilePrefix + "*.bak")
                    .OrderByDescending(f => f.Name, StringComparer.OrdinalIgnoreCase)   // el nombre lleva la fecha y hora
                    .ThenByDescending(f => f.CreationTimeUtc)
                    .Skip(Math.Max(1, keepCount));
                foreach (var f in old)
                {
                    try { f.Delete(); purged.Add(f.Name); }
                    catch (Exception ex) { Log("AVISO  no se pudo borrar " + f.FullName + ": " + ex.Message); }
                }
            }
            catch (Exception ex) { Log("AVISO  retención en " + folder + ": " + ex.Message); }
            return purged;
        }

        private static void Log(string line)
        {
            try
            {
                Directory.CreateDirectory(DefaultFolder);
                File.AppendAllText(LogFile, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "  " + line + Environment.NewLine);
            }
            catch { }
        }

        // ===================== Estado =====================

        /// <summary>
        /// Último respaldo según SQL Server (msdb: sirve también desde una caja cliente). Si el usuario de la base
        /// no puede leer msdb, se usa el .bak más nuevo de la carpeta local.
        /// </summary>
        public static BackupStatus GetStatus(bool checkTask = true)
        {
            var cfg = LoadConfig();
            var status = new BackupStatus { IsLocalServer = IsLocalSqlServer() };

            try
            {
                var last = Db.Query(@"SELECT TOP (1) bs.backup_finish_date, bmf.physical_device_name
                                      FROM msdb.dbo.backupset bs
                                      JOIN msdb.dbo.backupmediafamily bmf ON bmf.media_set_id = bs.media_set_id
                                      WHERE bs.database_name = @db AND bs.type = 'D'
                                      ORDER BY bs.backup_finish_date DESC",
                    rd => new { Fecha = Db.Date(rd, "backup_finish_date"), Archivo = Db.Str(rd, "physical_device_name") },
                    "@db", Db.DatabaseName).FirstOrDefault();
                if (last != null)
                {
                    status.LastBackupDate = last.Fecha;
                    status.LastFileName = SafeFileName(last.Archivo);
                }
            }
            catch { /* sin permiso en msdb: se mira la carpeta */ }

            try
            {
                string folder = FolderOf(cfg);
                var files = Directory.Exists(folder) ? new DirectoryInfo(folder).GetFiles(FilePrefix + "*.bak") : new FileInfo[0];
                status.LocalCount = files.Length;
                var newest = files.OrderByDescending(f => f.LastWriteTime).FirstOrDefault();
                if (newest != null && (!status.LastBackupDate.HasValue || newest.LastWriteTime > status.LastBackupDate.Value))
                {
                    status.LastBackupDate = newest.LastWriteTime;
                    status.LastFileName = newest.Name;
                }
            }
            catch { }

            status.IsOverdue = !status.LastBackupDate.HasValue || (DateTime.Now - status.LastBackupDate.Value).TotalDays > cfg.AlertDays;
            if (checkTask) status.TaskInstalled = IsScheduledTaskInstalled();
            return status;
        }

        private static string SafeFileName(string path)
        {
            try { return Path.GetFileName(path); } catch { return path; }
        }

        // ===================== Programador de tareas de Windows =====================

        /// <summary>
        /// Crea (o reemplaza) la tarea diaria que ejecuta <c>RestoOS.exe --backup --retain N</c> con el usuario actual.
        /// Si la PC estaba apagada a esa hora, la tarea corre en cuanto se pueda (StartWhenAvailable).
        /// </summary>
        public static (bool Ok, string Message) InstallScheduledTask(string dailyTime, int retentionCount)
        {
            if (!TryParseTime(dailyTime, out var time)) return (false, "La hora debe tener el formato HH:mm (por ejemplo 03:00).");
            string exe = Environment.ProcessPath;
            if (string.IsNullOrEmpty(exe) || !File.Exists(exe)) return (false, "No se encontró la ruta de RestoOS.exe.");

            string start = DateTime.Today.Add(time).ToString("yyyy-MM-dd'T'HH:mm:ss", CultureInfo.InvariantCulture);
            string user = string.IsNullOrEmpty(Environment.UserDomainName) ? Environment.UserName : Environment.UserDomainName + "\\" + Environment.UserName;
            string args = "--backup --retain " + Math.Max(1, retentionCount).ToString(CultureInfo.InvariantCulture);

            string xml =
                "<?xml version=\"1.0\" encoding=\"UTF-16\"?>\r\n" +
                "<Task version=\"1.2\" xmlns=\"http://schemas.microsoft.com/windows/2004/02/mit/task\">\r\n" +
                "  <RegistrationInfo><Description>Respaldo diario de la base RestoOS (creado desde RestoOS).</Description></RegistrationInfo>\r\n" +
                "  <Triggers>\r\n" +
                "    <CalendarTrigger>\r\n" +
                "      <StartBoundary>" + start + "</StartBoundary>\r\n" +
                "      <Enabled>true</Enabled>\r\n" +
                "      <ScheduleByDay><DaysInterval>1</DaysInterval></ScheduleByDay>\r\n" +
                "    </CalendarTrigger>\r\n" +
                "  </Triggers>\r\n" +
                "  <Principals>\r\n" +
                "    <Principal id=\"Author\">\r\n" +
                "      <UserId>" + SecurityElement.Escape(user) + "</UserId>\r\n" +
                "      <LogonType>InteractiveToken</LogonType>\r\n" +
                "      <RunLevel>LeastPrivilege</RunLevel>\r\n" +
                "    </Principal>\r\n" +
                "  </Principals>\r\n" +
                "  <Settings>\r\n" +
                "    <MultipleInstancesPolicy>IgnoreNew</MultipleInstancesPolicy>\r\n" +
                "    <DisallowStartIfOnBatteries>false</DisallowStartIfOnBatteries>\r\n" +
                "    <StopIfGoingOnBatteries>false</StopIfGoingOnBatteries>\r\n" +
                "    <StartWhenAvailable>true</StartWhenAvailable>\r\n" +
                "    <ExecutionTimeLimit>PT1H</ExecutionTimeLimit>\r\n" +
                "    <Enabled>true</Enabled>\r\n" +
                "  </Settings>\r\n" +
                "  <Actions Context=\"Author\">\r\n" +
                "    <Exec>\r\n" +
                "      <Command>" + SecurityElement.Escape(exe) + "</Command>\r\n" +
                "      <Arguments>" + SecurityElement.Escape(args) + "</Arguments>\r\n" +
                "      <WorkingDirectory>" + SecurityElement.Escape(Path.GetDirectoryName(exe)) + "</WorkingDirectory>\r\n" +
                "    </Exec>\r\n" +
                "  </Actions>\r\n" +
                "</Task>\r\n";

            string tmp = Path.Combine(Path.GetTempPath(), "RestoOS_BackupDiario_" + Guid.NewGuid().ToString("N") + ".xml");
            try
            {
                File.WriteAllText(tmp, xml, Encoding.Unicode);
                var (code, output) = RunSchtasks("/Create", "/F", "/TN", TaskName, "/XML", tmp);
                return code == 0
                    ? (true, "Respaldo diario programado a las " + time.ToString(@"hh\:mm") + " (tarea " + TaskName + ").")
                    : (false, "Windows no permitió crear la tarea programada:\n" + output);
            }
            catch (Exception ex)
            {
                return (false, "No se pudo crear la tarea programada: " + ex.Message);
            }
            finally
            {
                try { File.Delete(tmp); } catch { }
            }
        }

        public static (bool Ok, string Message) RemoveScheduledTask()
        {
            if (!IsScheduledTaskInstalled()) return (true, "No había respaldo diario programado.");
            try
            {
                var (code, output) = RunSchtasks("/Delete", "/F", "/TN", TaskName);
                return code == 0 ? (true, "Respaldo diario desactivado.") : (false, "No se pudo quitar la tarea programada:\n" + output);
            }
            catch (Exception ex)
            {
                return (false, "No se pudo quitar la tarea programada: " + ex.Message);
            }
        }

        public static bool IsScheduledTaskInstalled()
        {
            try { return RunSchtasks("/Query", "/TN", TaskName).ExitCode == 0; }
            catch { return false; }
        }

        private static (int ExitCode, string Output) RunSchtasks(params string[] args)
        {
            var psi = new ProcessStartInfo("schtasks.exe")
            {
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true
            };
            try
            {
                // schtasks escribe en la página de códigos OEM de la consola (tildes en Windows en español).
                Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
                var oem = Encoding.GetEncoding(CultureInfo.CurrentCulture.TextInfo.OEMCodePage);
                psi.StandardOutputEncoding = oem;
                psi.StandardErrorEncoding = oem;
            }
            catch { }
            foreach (var a in args) psi.ArgumentList.Add(a);

            using (var p = Process.Start(psi))
            {
                var stdout = p.StandardOutput.ReadToEndAsync();
                var stderr = p.StandardError.ReadToEndAsync();
                if (!p.WaitForExit(20000))
                {
                    try { p.Kill(); } catch { }
                    return (-1, "schtasks no respondió.");
                }
                return (p.ExitCode, (stdout.Result + stderr.Result).Trim());
            }
        }

        /// <summary>Guarda la programación y crea o quita la tarea de Windows.</summary>
        public static (bool Ok, string Message) SaveSchedule(bool enabled, string dailyTime, int retentionCount, string folder = null)
        {
            if (!TryParseTime(dailyTime, out var time)) return (false, "La hora debe tener el formato HH:mm (por ejemplo 03:00).");
            if (retentionCount < 1 || retentionCount > 365) return (false, "La cantidad de respaldos a conservar debe estar entre 1 y 365.");

            var cfg = LoadConfig();
            cfg.Enabled = enabled;
            cfg.DailyTime = time.ToString(@"hh\:mm");
            cfg.RetentionCount = retentionCount;
            if (!string.IsNullOrWhiteSpace(folder)) cfg.Folder = folder.Trim();
            try
            {
                Directory.CreateDirectory(FolderOf(cfg));
                SaveConfig(cfg);
            }
            catch (Exception ex) { return (false, "No se pudo guardar la configuración del respaldo: " + ex.Message); }

            return enabled ? InstallScheduledTask(cfg.DailyTime, cfg.RetentionCount) : RemoveScheduledTask();
        }

        // ===================== Línea de comandos =====================
        // RestoOS.exe --backup [--retain N]                         → respaldo silencioso (lo usa la tarea programada)
        // RestoOS.exe --install-backup [--time HH:mm] [--retain N] [--folder RUTA]
        //                                                           → programa el respaldo diario (lo puede usar el instalador)
        // RestoOS.exe --uninstall-backup                            → quita la tarea programada
        // Código de salida: 0 = bien, 1 = error, 2 = argumentos inválidos.

        public static int RunFromCli(string[] args)
        {
            int? retain = null;
            string raw = ArgValue(args, "--retain");
            if (raw != null)
            {
                if (!int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out int n) || n < 1) return 2;
                retain = n;
            }
            try { return RunBackup(retain).Ok ? 0 : 1; }
            catch (Exception ex)
            {
                Log("ERROR  " + ex.Message);
                return 1;
            }
        }

        public static int InstallFromCli(string[] args)
        {
            var cfg = LoadConfig();
            string time = ArgValue(args, "--time") ?? cfg.DailyTime;
            string raw = ArgValue(args, "--retain");
            int retain = cfg.RetentionCount;
            if (raw != null && (!int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out retain) || retain < 1)) return 2;
            if (!TryParseTime(time, out _)) return 2;
            string folder = ArgValue(args, "--folder");

            var (ok, message) = SaveSchedule(true, time, retain, folder);
            Log((ok ? "OK     " : "ERROR  ") + "instalación de la tarea: " + message.Replace(Environment.NewLine, " ").Replace("\n", " "));
            return ok ? 0 : 1;
        }

        public static int UninstallFromCli()
        {
            var cfg = LoadConfig();
            var (ok, message) = SaveSchedule(false, cfg.DailyTime, cfg.RetentionCount);
            Log((ok ? "OK     " : "ERROR  ") + message.Replace(Environment.NewLine, " ").Replace("\n", " "));
            return ok ? 0 : 1;
        }

        private static string ArgValue(string[] args, string name)
        {
            for (int i = 0; i + 1 < args.Length; i++)
                if (string.Equals(args[i], name, StringComparison.OrdinalIgnoreCase)) return args[i + 1];
            return null;
        }
    }
}
