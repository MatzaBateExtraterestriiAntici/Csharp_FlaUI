using System.Threading;
using System.Diagnostics;
using static AdrianD.DagUno.Automation.Environment.Configs;
using static AdrianD.DagUno.Automation.Environment.Fla_UI.AutomationWindowCreator;
using static AdrianD.DagUno.Automation.Environment.Fla_UI.WindowsExplorerUtils;

namespace AdrianD.DagUno.Automation.Environment
{
    class StartChromeApplication
    {
        /// <summary>
        /// Start the CHROME application.
        /// </summary>
        /// <param name="startTroughWindowsExplorer"> Should the start be done using the Windows Explorer UI window or trough the start process for Chrome. </param>
        public static void ChromeManualStart(bool startTroughWindowsExplorer)
        {
            if (Process.GetProcessesByName(@"chrome").Length == 0)
            {
                if (startTroughWindowsExplorer)
                {
                    StartWindowsExplorer(_BrowserBuildPath);
                    LaunchApplicationFileUsingExplorerFlaUI("Application", _ExeFileName);
                    CloseWindowsExplorerWindowFlaUI("Application", false);
                    FlaUIReturnChromeApplicationSession();
                    Thread.Sleep(2000);
                }
                else
                {
                    FlaUIReturnChromeApplicationSession();
                }
            }
        }
    }
}
