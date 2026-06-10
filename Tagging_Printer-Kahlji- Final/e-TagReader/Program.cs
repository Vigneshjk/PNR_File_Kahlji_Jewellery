using SoftwareLicense;
using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace _2CQR
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Prevent multiple instances
            if (IsAnotherInstanceRunning())
            {
                MessageBox.Show("Another instance of the application is already running.",
                    "Application Already Running", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string temp = System.IO.Path.GetFileNameWithoutExtension(System.Reflection.Assembly.GetEntryAssembly().Location);
            Process[] proc = System.Diagnostics.Process.GetProcessesByName(temp);
            Process P = System.Diagnostics.Process.GetCurrentProcess();
            if (proc.Length >= 2)
            {
                P.Kill();
            }
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            LicCheck lic = new LicCheck();
            lic.SoftwareNo = 9;
            lic.SInfo = "23856431";
            lic.SoftwareTypeDisplay = "2CQR_Tagging_Printer_PRNFile";
            lic.PathWorkingDirectory = @"C:\2CQR\PRN_Printer\";

            // License verification
            if (lic.LicChecker() == true)
            {
                Application.Run(new FrmLogin());
                lic.LastStsCheck();
            }
          
        }
        /// <summary>
        /// Checks if another instance of this application is already running.
        /// </summary>
        static bool IsAnotherInstanceRunning()
        {
            Process currentProcess = Process.GetCurrentProcess();
            Process[] processes = Process.GetProcessesByName(currentProcess.ProcessName);

            foreach (Process process in processes)
            {
                if (process.Id != currentProcess.Id)
                {
                    return true;
                }
            }
            return false;
        }
    }

}
