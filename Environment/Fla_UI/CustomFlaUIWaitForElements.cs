using NLog;
using System;
using NUnit.Framework;
using System.Diagnostics;
using FlaUI.Core.AutomationElements;
using static AdrianD.DagUno.Automation.Environment.LoggerUtils;
using static AdrianD.DagUno.Automation.Environment.Fla_UI.CustomFlaUIFindElements;
using static AdrianD.DagUno.Automation.Environment.ScreenshotVideoCapture.ScreenshotCapture;

namespace AdrianD.DagUno.Automation.Environment.Fla_UI
{
    /// <summary>
    /// Class that contains Custom Fla UI wait for elements methods
    /// </summary>
    class CustomFlaUIWaitForElements
    {
        private static Logger log;

        public CustomFlaUIWaitForElements()
        {
            log = ReturnLoggerSession(false);
        }

        /// <summary>
        /// Helper method to ensure the script waits even when the application is frozen on complex loading.
        /// </summary>
        /// <param name="interval"></param>
        /// <returns></returns>
        private static AutomationElement WaitForElement(Window FlaUIW, string automationId, TimeSpan timeout, TimeSpan interval)
        {
            var elem = FlaUI.Core.Tools.Retry.WhileException(() => FlaUIW.FindFirstDescendant(cf => cf.ByAutomationId(automationId)), timeout: timeout, throwOnTimeout: false, interval: interval).Result;
            return elem;
        }

        /// <summary>
        /// Wait UNTIL a certain element is present in the application, if not found in the given time frame throw an exception. 
        /// </summary>
        /// <param name="FlaUIW"> Window used to search for the element. </param>
        /// <param name="automationId"> ID value of the element. </param>
        /// <param name="xPath"> (Optional) Xpath value of the element. (default = null) </param>
        /// <param name="timeSpan"> (Optional) Time to wait until found. (default = 0) </param>
        public static void WaitUntilElementIsPresentAndIsEnabled(Window FlaUIW, string automationId, TimeSpan? timeSpan = null)
        {
            if (timeSpan == null) { timeSpan = TimeSpan.FromSeconds(5); }
            try
            {
                AutomationElement found = null;
                Stopwatch watch = new Stopwatch();
                watch.Start();
                do
                {
                    found = WaitForElement(FlaUIW, automationId, timeout: TimeSpan.FromMinutes(3), interval: TimeSpan.FromSeconds(5));
                } while (found == null && watch.ElapsedMilliseconds < timeSpan.Value.TotalMilliseconds);
                if (found == null)
                    throw new Exception($"FAIL --- Element not found: using '{automationId}' (automationId) --- wait time: {timeSpan}");
            }
            catch (Exception e)
            {
                ReturnLoggerSession(false).Debug(e.Message);
                TakeScreenshotAndAddAsTestAttachment(DateTime.Now.ToString(@"dd.MM.yyyy - HH_mm_ss"));
                Assert.IsNull(e.Message);
            }
        }

        /// <summary>
        /// Wait UNTIL a certain element is present in the application, if not found in the given time frame throw an exception. 
        /// </summary>
        /// <param name="FlaUIW"> Window used to search for the element. </param>
        /// <param name="automationId"> ID value of the element. </param>
        /// <param name="xPath"> (Optional) Xpath value of the element. (default = null) </param>
        /// <param name="timeSpan"> (Optional) Time to wait until found. (default = 0) </param>
        public static void WaitUntilElementIsPresent(Window FlaUIW, string automationId, string xPath = null, TimeSpan? timeSpan = null)
        {
            if (timeSpan == null) { timeSpan = TimeSpan.FromSeconds(5); }
            try
            {
                AutomationElement found = null;
                Stopwatch watch = new Stopwatch();
                watch.Start();
                do
                {
                    found = ReturnFoundElement(FlaUIW, automationId, xPath);
                } while (found == null && watch.Elapsed < timeSpan);
                if (found == null)
                    throw new Exception(String.Format("FAIL --- Element not found: using '{0}' (automationId) or '{1}' (xPath) --- wait time: {2}", automationId, xPath, timeSpan));
            }
            catch (Exception e)
            {
                ReturnLoggerSession(false).Debug(e.Message);
                TakeScreenshotAndAddAsTestAttachment(DateTime.Now.ToString(@"dd.MM.yyyy - HH_mm_ss"));
                Assert.IsNull(e.Message);
            }
        }

        /// <summary>
        /// Wait UNTIL a certain element is present in the application, if not found in the given time frame throw an exception. 
        /// </summary>
        /// <param name="FlaUIW"> Window used to search for the element. </param>
        /// <param name="automationId"> ID value of the element. </param>
        /// <param name="xPath"> (Optional) Xpath value of the element. (default = null) </param>
        /// <param name="timeSpan"> (Optional) Time to wait until found. (default = 0) </param>
        public static void WaitUntilElementIsPresent(Window FlaUIW, string firstElementAutoId, string secondElementAutoId, string thirdElementAutoId, TimeSpan? timeSpan = null)
        {
            if (timeSpan == null) { timeSpan = TimeSpan.FromSeconds(5); }
            try
            {
                AutomationElement found = null;
                Stopwatch watch = new Stopwatch();
                watch.Start();
                do
                {
                    if (thirdElementAutoId == null)
                        found = FlaUIW.FindFirstDescendant(cf => cf.ByAutomationId(firstElementAutoId)).FindFirstDescendant(cf => cf.ByAutomationId(secondElementAutoId));
                    else
                        found = FlaUIW.FindFirstDescendant(cf => cf.ByAutomationId(firstElementAutoId)).FindFirstDescendant(cf => cf.ByAutomationId(secondElementAutoId)).FindFirstDescendant(cf => cf.ByAutomationId(thirdElementAutoId));
                } while (found == null && watch.Elapsed < timeSpan);
                if (found == null)
                    throw new Exception($"FAIL --- Element not found: using automation id: {firstElementAutoId}, then automation id: {secondElementAutoId}, then automation id: {thirdElementAutoId}");
            }
            catch (Exception e)
            {
                ReturnLoggerSession(false).Debug(e.Message);
                TakeScreenshotAndAddAsTestAttachment(DateTime.Now.ToString(@"dd.MM.yyyy - HH_mm_ss"));
                Assert.IsNull(e.Message);
            }
        }

        /// <summary>
        /// Wait UNTIL a certain element is present in the application, if not found in the given time frame throw an exception. 
        /// </summary>
        /// <param name="FlaUIW"> Window used to search for the element. </param>
        /// <param name="automationId"> ID value of the element. </param>
        /// <param name="xPath"> (Optional) Xpath value of the element. (default = null) </param>
        /// <param name="timeSpan"> (Optional) Time to wait until found. (default = 0) </param>
        public static void WaitUntilElementIsPresent(AutomationElement ele, TimeSpan? timeSpan = null)
        {
            if (timeSpan == null) { timeSpan = TimeSpan.FromSeconds(5); }
            try
            {
                bool found = false;
                Stopwatch watch = new Stopwatch();
                watch.Start();
                do
                {
                    found = ele.IsEnabled;
                } while (found == false && watch.Elapsed < timeSpan);
                if (found == false)
                    throw new Exception(String.Format("FAIL --- Element not found: '{0}' --- wait time: {1}", ele, timeSpan));
            }
            catch (Exception e)
            {
                ReturnLoggerSession(false).Debug(e.Message);
                TakeScreenshotAndAddAsTestAttachment(DateTime.Now.ToString(@"dd.MM.yyyy - HH_mm_ss"));
                Assert.IsNull(e.Message);
            }
        }

        /// <summary>
        /// Wait WHILE a certain element is present in the application, if still found in the given time frame throw an exception. 
        /// </summary>
        /// <param name="FlaUIW"> Window used to search for the element. </param>
        /// <param name="automationId"> ID value of the element. </param>
        /// <param name="xPath"> (Optional) Xpath value of the element. (default = null) </param>
        /// <param name="timeSpan"> (Optional) Time to wait while element is still found. (default = 0) </param>
        public static void WaitWhileElementIsPresent(Window FlaUIW, string automationId, string xPath = null, TimeSpan? timeSpan = null)
        {
            if (timeSpan == null) { timeSpan = TimeSpan.FromSeconds(5); }
            try
            {
                AutomationElement found = null;
                Stopwatch watch = new Stopwatch();
                watch.Start();
                do
                {
                    found = ReturnFoundElement(FlaUIW, automationId, xPath);
                } while (found != null && watch.Elapsed < timeSpan);
                if (found != null)
                    throw new Exception(String.Format("Element still found: using '{0}' (automationId) or '{1}' (xPath) --- wait time: {2}", automationId, xPath, timeSpan));
            }
            catch (Exception e)
            {
                TestContext.Error.WriteLine(e.Message);
                TakeScreenshotAndAddAsTestAttachment(DateTime.Now.ToString(@"dd.MM.yyyy - HH_mm_ss"));
                Assert.IsNull(e.Message);
            }
        }

        public static void WaitWhileElementIsPresent(AutomationElement ele, TimeSpan? timeSpan = null)
        {
            if (timeSpan == null) { timeSpan = TimeSpan.FromSeconds(5); }
            try
            {
                bool offscreen = ele.IsOffscreen;
                Stopwatch watch = new Stopwatch();
                watch.Start();
                do
                {
                    offscreen = ele.IsOffscreen;
                } while (offscreen != true && watch.Elapsed < timeSpan);
                if (offscreen != true)
                    throw new Exception(String.Format("Element still found: name '{0}' --- wait time: {1}", ele.Properties.Name, timeSpan));
            }
            catch (Exception e)
            {
                ReturnLoggerSession(false).Debug(e.Message);
                TakeScreenshotAndAddAsTestAttachment(DateTime.Now.ToString(@"dd.MM.yyyy - HH_mm_ss"));
                Assert.IsNull(e.Message);
            }
        }
    }
}
