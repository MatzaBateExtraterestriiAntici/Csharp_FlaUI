using NLog;
using System;
using FlaUI.UIA3;
using FlaUI.Core;
using System.Diagnostics;
using FlaUI.Core.AutomationElements;
using static AdrianD.DagUno.Automation.Environment.LoggerUtils;

namespace AdrianD.DagUno.Automation.Environment.Fla_UI
{
    class WindowsExplorerUtils
    {
        private static Logger log;

        public WindowsExplorerUtils()
        {
            log = ReturnLoggerSession(false);
        }

        /// <summary>
        /// Start the Windows Explorer and point to the needed folder.
        /// </summary>
        /// <param name="PathTowardsNeededApplication"> The needed PATH to be opened. </param> 
        public static void StartWindowsExplorer(string PathTowardsNeededApplication)
        {
            // Start a 'Windows Explorer' window to the needed path.
            Process.Start("explorer.exe", PathTowardsNeededApplication);
            ReturnLoggerSession(false).Debug("Started Explorer.exe with the path '{0}'", PathTowardsNeededApplication);
        }

        /// <summary>
        /// Locates and returns the Windows Explorer window.
        /// </summary>
        /// <param name="WindowName"> The name of the window that is searched for. </param>
        /// <returns> Returns a FlaUI Core Window element with the Windows Explorer window.</returns>
        public static FlaUI.Core.AutomationElements.Window FindWindowsExplorerSessionFlaUI(string WindowName)
        {
            // Create the UIA3 automation base object
            var automation = new UIA3Automation();
            // Stopwatch object used to track the elapsed time for the proccess attachment
            Stopwatch watch = new Stopwatch();
            // Start the stopwatch
            watch.Start();
            // Retry the action of attaching the FlaUIAutomation to the proper process for a certain amount of time.
            while (watch.Elapsed < TimeSpan.FromSeconds(30))
            {
                try
                {
                    foreach (Process proc in Process.GetProcesses())
                    {
                        if (proc.ProcessName == "explorer")
                        {
                            if (proc.MainWindowTitle == WindowName)
                            {
                                var window = Application.Attach(proc.Id).GetMainWindow(automation);
                                window.SetForeground();
                                window.WaitUntilEnabled();
                                window.DrawHighlight(true, System.Drawing.Color.Red, TimeSpan.FromMilliseconds(200));
                                ReturnLoggerSession(false).Debug("Found the windows explorer session.");
                                return window;
                            }
                        }
                    }
                }
                catch { }
            }
            return null;
        }

        /// <summary>
        /// Launches the needed application .exe using Windows Explorer.
        /// </summary>
        /// <param name="WindowName"> The name of the window that is searched for. </param>
        /// <param name="FullNameOfExeFile"> The full name (including extenssion) of the file that is needed to be launched. </param>
        public static void LaunchApplicationFileUsingExplorerFlaUI(string WindowName, string FullNameOfExeFile)
        {
            var WindowsExplorerSession = FindWindowsExplorerSessionFlaUI(WindowName);
            string applicationXpathValue = "//*[@Name='" + FullNameOfExeFile + "']";
            try
            {
                WindowsExplorerSession.FindFirstByXPath(applicationXpathValue).WaitUntilClickable();
                WindowsExplorerSession.FindFirstByXPath(applicationXpathValue).DoubleClick();
            }
            catch
            {
                WindowsExplorerSession.FindFirstByXPath("//SplitButton[@AutomationId='System.ItemNameDisplay']").Click();
                WindowsExplorerSession.FindFirstByXPath("//SplitButton[@AutomationId='System.ItemTypeText']").Click();
                WindowsExplorerSession.FindFirstByXPath(applicationXpathValue).DoubleClick();
            }
            ReturnLoggerSession(false).Debug("Application .exe file launched ({0})", FullNameOfExeFile);
        }

        /// <summary>
        /// Closes the needed Windows Explorer window.
        /// </summary>
        /// <param name="WindowName"> The name of the window that is searched for. </param>
        /// <param name="closeTroughUI"> Boolean to close the window trough the UI or not. </param>
        public static void CloseWindowsExplorerWindowFlaUI(string WindowName, bool closeTroughUI = false)
        {
            var WindowsExplorerSession = FindWindowsExplorerSessionFlaUI(WindowName);
            if (closeTroughUI)
            {
                // Click the 'Close button' on the Windows Explorer window
                WindowsExplorerSession.FindFirstByXPath("//*[@Name='Close']").WaitUntilClickable();
                WindowsExplorerSession.FindFirstByXPath("//*[@Name='Close']").Click();
            } 
            else
            {
                // Close the Windows Explorer session automatically
                WindowsExplorerSession.Close();
            }
            ReturnLoggerSession(false).Debug("Click the 'Close' button on the explorer window for '{0}'.", WindowName.ToUpper()); // LOG
        }
    }
}
