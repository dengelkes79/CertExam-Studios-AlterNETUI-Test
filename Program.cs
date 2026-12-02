using Alternet.UI;
using System;

namespace CertExam_Studios_AlterNETUI_Test
{
    internal class Program
    {
        [STAThread]
        public static void Main(string[] args)
        {
            var application = new Application();
            if (OperatingSystem.IsWindows()) WebBrowser.IsEdgeBackendEnabled = true;
            WebBrowser.SetLatestBackend();
            var window = new MainWindow();

            application.Run(window);

            window.Dispose();
            application.Dispose();
        }
    }
}

