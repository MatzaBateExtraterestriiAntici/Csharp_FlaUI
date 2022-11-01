using NLog;
using System;
using NUnit.Framework;
using FlaUI.Core.AutomationElements;
using static AdrianD.DagUno.Automation.Environment.LoggerUtils;
using static AdrianD.DagUno.Automation.Environment.ScreenshotVideoCapture.ScreenshotCapture;

namespace AdrianD.DagUno.Automation.Environment.Fla_UI
{
    /// <summary>
    /// Class that contains Custom Fla UI Assertion methods.
    /// </summary>
    class CustomFlaUIAssertions
    {
        private static Logger log;

        public CustomFlaUIAssertions()
        {
            log = ReturnLoggerSession(false);
        }

        /// <summary>
        /// Custom FlaUI method to verify that the element exists and is enabled (not off screen).
        /// </summary>
        /// <param name="automationElementToVerify"> Automation element to be verified. </param>
        public static void CustomAssertElementExistsAndIsEnabledNotOffscreen(AutomationElement automationElementToVerify)
        {
            try
            {
                Assert.IsNotNull(automationElementToVerify, " Exists, enabled and visible': {0} - Assertion failed", automationElementToVerify);
                automationElementToVerify.DrawHighlight(false, System.Drawing.Color.Green, TimeSpan.FromMilliseconds(200));
                Assert.IsTrue(automationElementToVerify.Properties.IsEnabled);
                Assert.IsFalse(automationElementToVerify.Properties.IsOffscreen);
                ReturnLoggerSession(false).Debug("'Exists, enabled and visible': Assert that the element is used not OffScreen and Enabled: {0}", automationElementToVerify.Properties.Name);
            }
            catch
            {
                ReturnLoggerSession(false).Debug("FAILED --- Exists, enabled and visible': {0} - Assertion failed", automationElementToVerify);
                TakeScreenshotAndAddAsTestAttachment(DateTime.Now.ToString(@"dd.MM.yyyy - HH_mm_ss"));
            }
        }

        /// <summary>
        /// Custom FlaUI method to verify that the element does not exist.
        /// </summary>
        /// <param name="automationElementToVerify"> Automation element to be verified. </param>
        public static void CustomAssertElementDoesNotExist(AutomationElement automationElementToVerify)
        {
            try
            {
                Assert.IsNull(automationElementToVerify);
                ReturnLoggerSession(false).Debug("Assert that the element that has the name '{0}' and (id) '{1}' does not exist in the UI.", automationElementToVerify.Properties.Name, automationElementToVerify.Properties.AutomationId);
            }
            catch
            {
                ReturnLoggerSession(false).Debug("FAILED --- The element name '{0}' and (id) '{1}' - Was found in the UI.", automationElementToVerify.Properties.Name, automationElementToVerify.Properties.AutomationId);
                TakeScreenshotAndAddAsTestAttachment(DateTime.Now.ToString(@"dd.MM.yyyy - HH_mm_ss"));
            }
        }
    }
}
