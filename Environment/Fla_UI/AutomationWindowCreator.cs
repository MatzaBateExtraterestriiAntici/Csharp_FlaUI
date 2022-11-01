using System;
using FlaUI.UIA3;
using FlaUI.Core;
using FlaUI.Core.Input;
using System.Diagnostics;
using FlaUI.Core.AutomationElements;
using static AdrianD.DagUno.Automation.Environment.Configs;
using static AdrianD.DagUno.Automation.Environment.LoggerUtils;

namespace AdrianD.DagUno.Automation.Environment.Fla_UI
{
    /// <summary>
    /// Automation window creator class that handles the starting of the required application, finding and attaching it to a FlaUI window object.
    /// </summary>
    public class AutomationWindowCreator
    {
        /// <summary>
        /// Find and return the required process, based on the expected process name value.
        /// </summary>
        /// <returns> Tupple with Process, string, bool as values. </returns>
        private static (Process Process, string MainWindowTitle, bool NavigateToAddress) FindAndReturnTheProcess()
        {
            // Stopwatch object used to track the elapsed time for finding the proper process
            Stopwatch watch = new Stopwatch();
            watch.Start();
            // Retry the action of finding the right process for 1 minute
            while (watch.Elapsed < TimeSpan.FromSeconds(60))
            {
                Process process;
                Process[] processes;
                string mainWindowTitle = string.Empty;
                bool navigateToAddress = false;

                // Reevaluate the list of all processes that have the name equal to the expected one.
                processes = Process.GetProcessesByName(_BrowserName);
                // Go to each process in the list of processes.
                foreach (var proc in processes)
                {
                    if (proc.MainWindowTitle == _MainWindowTitle)
                    {
                        // Assign the value to be expected for the MainWindowTitle validator string.
                        mainWindowTitle = _MainWindowTitle;
                        // Use the proper process.
                        process = proc;
                        ReturnLoggerSession(false).Debug(string.Format("Found the process with the title '{0}'.", _MainWindowTitle));
                        return (process, mainWindowTitle, navigateToAddress);
                    }
                    // In case the MainWindowTitle of the process is equal to the 'Empty tab' name then we will need to navigate to the proper address later.
                    else if (proc.MainWindowTitle == _MainWindowTitleEmptyTab)
                    {
                        // Assign the value to be expected for the MainWindowTitle validator string.
                        mainWindowTitle = _MainWindowTitleEmptyTab;
                        // Ensure that the navigateToAddress boolean will be true.
                        navigateToAddress = true;
                        // Use the proper process.
                        process = proc;
                        ReturnLoggerSession(false).Debug(string.Format("Found the process with the title '{0}'.", _MainWindowTitleEmptyTab));
                        return (process, mainWindowTitle, navigateToAddress);
                    }
                }
            }
            return (null, null, false);
        }

        /// <summary>
        /// Attach the required process and then return the FlaUI automation window element.
        /// </summary>
        /// <param name="process"> What process to use. </param>
        /// <param name="mainWindowTitle"> The value of the window title that is expected (retrieved from the method FindAndReturnTheProcess). </param>
        /// <param name="navigateToAddress"> Boolean value to ensure that the navigation is requred or not (retrieved from the method FindAndReturnTheProcess). </param>
        /// <returns> FlaUI automation window element. </returns>
        public static Window AttachAndReturnTheFlaUIAutomationToTheProperWindow(Process process, string mainWindowTitle, bool navigateToAddress)
        {
            // Create the UIA3 automation base object
            var automation = new UIA3Automation();
            // Create the window object to be returned after the proper process is attached to it
            Window window = null;
            // Stopwatch object used to track the elapsed time for the proccess attachment
            Stopwatch watch = new Stopwatch();

            // Attach the FlaUIAutomation to the proper process.
            using (process)
            {
                // Start the stopwatch
                watch.Start();
                // Retry the action of attaching the FlaUIAutomation to the proper process for a certain amount of time.
                while (watch.Elapsed < TimeSpan.FromSeconds(5))
                {
                    try
                    {
                        // Attach the proper process to a FlaUI AutomationElement Window object.
                        window = Application.Attach(process.Id).GetMainWindow(automation);
                        // Set the window to the foreground.
                        window.SetForeground();
                        // Wait until the window AutomationElement is clickable.
                        window.WaitUntilClickable();
                        ReturnLoggerSession(false).Debug(string.Format("FlaUI window element properly created and attached the process named '{0}'.", process.ProcessName));
                        break;
                    }
                    catch (Exception e)
                    {
                        ReturnLoggerSession(false).Debug(string.Format("An error occurred while trying to attach the FlaUI window element to the process '{0}'. Error encountered: '{1}'", process.ProcessName, e.InnerException.ToString()));
                    }
                }
                // Ensure that in case the 'MainWindowTitle' is the one expected for an empty tab and that the 'navigateToAddress' boolean is true, then 
                //          the proper web address is searched for.
                if (process.MainWindowTitle == mainWindowTitle && navigateToAddress)
                {
                    NavigateTheEmptyBrowserToTheNeededAddress(window);
                }
                // Log messages
                ReturnLoggerSession(false).Debug(string.Format("Properly reached the page having the title '{0}'.", window.Title));
                LoggerUtilsOthers.StartLogging("Application already open");
                LoggerUtilsOthers.WriteStartTestMessage();
                // Return the window object
                return window;
            }
        }

        /// <summary>
        /// Navigate the empty browser window to the required web address.
        /// </summary>
        /// <param name="window"> FlaUI automation window object to be used. </param>
        /// <returns> Boolean value if the navigation was performed or not (true = performed, false = not performed). </returns>
        public static bool NavigateTheEmptyBrowserToTheNeededAddress(Window window)
        {
            // Stopwatch object used to track the elapsed time for the browser navigation
            Stopwatch watch = new Stopwatch();
            // Start the stopwatch
            watch.Start();
            // Retry the action of browser navigation for a certain amount of time.
            while (watch.Elapsed < TimeSpan.FromSeconds(5))
            {
                try
                {
                    // Get the address input box for the browser window
                    AutomationElement addressInput = window.FindFirstByXPath("//*[@Name='Address and search bar']");
                    // Wait until the addressInput element is clickable
                    addressInput.WaitUntilClickable();
                    // Focus on the addressInput element
                    addressInput.Focus();
                    // Enter the text value in the 'Address and search bar' (similar to using the keyboard, one letter at a time) -- main difference from setting the .Text = ... where the value is introduced all at once --- addressInput.AsTextBox().Text = _WebAddress;
                    addressInput.AsTextBox().Enter(_WebAddress);
                    // Navigate away then back to the input box, needed in order to ensure that the action of pressing the ENTER key is properly registered
                    window.Click();
                    addressInput.Click();
                    // Press the ENTER key to start navigating to the proper address.
                    Keyboard.PressVirtualKeyCode(0x0D); // Enter key = 0x0D -> https://learn.microsoft.com/en-us/windows/win32/inputdev/virtual-key-codes
                    // Wait until the window element is enabled.
                    window.WaitUntilClickable();
                    LoggerUtilsOthers.StartLogging("Navigation was required");
                    ReturnLoggerSession(false).Debug(string.Format("Navigated to the address '{0}'.", _WebAddress));
                    // In case the navigation worked properly return 'true' than stop the execution
                    return true;
                }
                catch (Exception e)
                {
                    ReturnLoggerSession(false).Debug(string.Format("An error occurred while trying to navigate the browser to the address '{0}'. Error encountered: '{1}'", _WebAddress, e.InnerException.ToString()));
                }
            }
            return false;
        }

        /// <summary>
        /// Method needed to create the process if it does not exist (the length of the processes list with a specific name is 0)
        /// </summary>
        /// <returns></returns>
        public static bool CreateTheProcessIfNotExistent()
        {          
            // List of all processes that have the name equal to the expected one.
            var processes = Process.GetProcessesByName(_BrowserName);
            ReturnLoggerSession(false).Debug(string.Format("Found processes with the name '{0}' a total number of '{1}'.", _BrowserName, processes.Length));

            if (Process.GetProcessesByName(_BrowserName).Length == 0)
            {
                ReturnLoggerSession(false).Debug(string.Format("Starting a process with the name '{0}'.", _BrowserName));
                // Create the arguments variable having the value of the needed page to navigate to.
                string arguments = _WebAddress;
                // Create the ProcessStartInfo object.
                ProcessStartInfo startInfo = new ProcessStartInfo();
                // Add the name of the file to be started to the ProcessStartInfo object.
                startInfo.FileName = _BrowserBuildPath + _ExeFileName;
                // Add the arguments for starting the ProcessStartInfo object.
                startInfo.Arguments = arguments;
                // Set the value true for the Shell execution of the ProcessStartInfo object.
                startInfo.UseShellExecute = true;
                // Start the process using the ProcessStartInfo values.
                Process.Start(startInfo);
                LoggerUtilsOthers.StartLogging("New launch");
                return true;
            }
            return false;
        }

        /// <summary>
        /// Create or attach to a Chrome session process and then return the MainWindow element.
        /// </summary>
        /// <returns> MainWindow element for the Chrome application to be used in the test. </returns>
        public static Window FlaUIReturnChromeApplicationSession()
        {
            // Create the process if it does not already exist. If it already exists move to the next method where we must identify what process we need.
            CreateTheProcessIfNotExistent();
            // Find and return the required process (there might be several processes with the same name running at the same time).
            var findTheProperProcess = FindAndReturnTheProcess();
            // Attach the FlaUI window automation to the reqiured proccess and return the window object to be used in testing.
            return AttachAndReturnTheFlaUIAutomationToTheProperWindow(findTheProperProcess.Process, findTheProperProcess.MainWindowTitle, findTheProperProcess.NavigateToAddress);
        }
    }
}
