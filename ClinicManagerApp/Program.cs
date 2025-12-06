using ClinicManagerApp.Core.Models;
using ClinicManagerApp.Data.Persistence;
using ClinicManagerApp.Data.Services;

namespace ClinicManagerApp
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            Appointment appointment = new Appointment();
            ApplicationConfiguration.Initialize();

            var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            var dataDir = Path.Combine(appData, "ClinicManager");
            Directory.CreateDirectory(dataDir);
            var dbPath = Path.Combine(dataDir, "clinic.db");
            var connectionStr = $"Data Source = {dbPath}";

            RuntimeStore.Instance.UseStore(connectionStr); //injects the database dependency into the runtimestore instance
            RuntimeStore.Instance.LoadFromSqlite();

            Application.Run(new MainForm());
        }
    }
}