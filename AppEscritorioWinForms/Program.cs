using System;
using System.Linq;
using System.Windows.Forms;

namespace RestoOS
{
    internal static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// Base de datos → login → ventana principal (ShellForm). "Cambiar perfil" vuelve al login.
        /// Con argumentos de respaldo corre sin ventanas (tarea programada / instalador): ver Data/BackupService.cs.
        /// </summary>
        [STAThread]
        static int Main(string[] args)
        {
            if (args != null && args.Length > 0)
            {
                if (args.Contains("--backup", StringComparer.OrdinalIgnoreCase)) return Data.BackupService.RunFromCli(args);
                if (args.Contains("--install-backup", StringComparer.OrdinalIgnoreCase)) return Data.BackupService.InstallFromCli(args);
                if (args.Contains("--uninstall-backup", StringComparer.OrdinalIgnoreCase)) return Data.BackupService.UninstallFromCli();
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Conecta con SQL Server y crea la base RestoOS la primera vez.
            if (!Data.Db.StartupCheck()) return 0;

            while (true)
            {
                string role;
                using (var loginForm = new Forms.LoginForm())
                {
                    if (loginForm.ShowDialog() != DialogResult.OK) return 0;
                    role = loginForm.Role;
                }

                using (var shell = new Shell.ShellForm(role))
                {
                    Application.Run(shell);
                    if (!shell.ChangeProfileRequested) return 0;
                }
                Data.Sesion.Cerrar();
            }
        }
    }
}
