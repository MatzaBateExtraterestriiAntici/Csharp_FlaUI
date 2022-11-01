using NLog;
using System;
using NUnit.Framework;
using System.Threading;
using FlaUI.Core.Input;
using FlaUI.Core.Definitions;
using FlaUI.Core.AutomationElements;
using static AdrianD.DagUno.Automation.Environment.LoggerUtils;
using static AdrianD.DagUno.Automation.Environment.ScreenshotVideoCapture.ScreenshotCapture;
using static AdrianD.DagUno.Automation.Environment.CustomAssertions.Assertions.CustomAssertions;

namespace AdrianD.DagUno.Automation.Environment.Fla_UI
{
    /// <summary>
    /// Class that contains Custom Fla UI control methods.
    /// </summary>
    public class CustomFlaUIControls
    {
        private static Logger log;

        public CustomFlaUIControls()
        {
            log = ReturnLoggerSession(false);
        }

        /// <summary>
        /// Custom FlaUI method to click on a certain element.
        /// </summary>
        /// <param name="automationElement"> Automation element to be clicked. </param>
        /// <param name="visuallyShowTheMouseMoving"> Booean value to show or not the mouse pointer movement. </param>
        /// <param name="rightClick"> Boolean value to indicate if it should be a LEFT or RIGHT click. </param>
        public static void CustomFlaUIClick(AutomationElement automationElement, bool visuallyShowTheMouseMoving = true, bool rightClick = false)
        {
            try
            {
                Assert.IsNotNull(automationElement);
                automationElement.WaitUntilClickable(TimeSpan.FromSeconds(3));
                if (visuallyShowTheMouseMoving)
                {
                    Mouse.MoveTo(automationElement.BoundingRectangle.Left, automationElement.BoundingRectangle.Top);
                    Thread.Sleep(200);
                }
                if (automationElement.Patterns.ScrollItem.ToString() == "Yes")
                {
                    automationElement.Focus();
                    automationElement.Patterns.ScrollItem.Pattern.ScrollIntoView();
                }
                if (!rightClick)
                    automationElement.Click(visuallyShowTheMouseMoving);
                else
                    automationElement.RightClick(visuallyShowTheMouseMoving);
                ReturnLoggerSession(false).Debug("Perform CLICK action on the element --- ID: \"{0}\", name: \"{1}\", type: \"{2}\"", automationElement.Properties.AutomationId, automationElement.Properties.Name, automationElement.Properties.ControlType);
            }
            catch (Exception e)
            {
                if (!(e is NullReferenceException))
                    ReturnLoggerSession(false).Debug("EXCEPTION CAUGHT - on trying to click on the element --- ID: \"{0}\", name: \"{1}\", type: \"{2}\"", automationElement.Properties.AutomationId, automationElement.Properties.Name, automationElement.Properties.ControlType);
                ReturnLoggerSession(false).Debug(e, "EXCEPTION MESSAGE - {0}", e.InnerException);
                TakeScreenshotAndAddAsTestAttachment(DateTime.Now.ToString(@"dd.MM.yyyy - HH_mm_ss"));
            }
        }

        /// <summary>
        /// Custom FlaUI method to tap on a certain element.
        /// </summary>
        /// <param name="automationElement"> Automation element to be tapped. </param>
        public static void CustomFlaUITap(AutomationElement automationElement)
        {
            try
            {
                Assert.IsNotNull(automationElement);
                automationElement.WaitUntilClickable(TimeSpan.FromSeconds(3));
                automationElement.DrawHighlight(false, System.Drawing.Color.LightYellow, TimeSpan.FromMilliseconds(200));
                if (automationElement.Patterns.ScrollItem.ToString() == "Yes")
                    automationElement.Focus();
                Mouse.MoveTo(automationElement.GetClickablePoint());
                Thread.Sleep(200);
                Touch.Tap(automationElement.GetClickablePoint());
                ReturnLoggerSession(false).Debug("Perform TAP action on the element --- {0}", automationElement);
            }
            catch (Exception e)
            {
                if (!(e is NullReferenceException))
                    ReturnLoggerSession(false).Debug("EXCEPTION CAUGHT - on trying to tap on the element --- {0}", automationElement);
                ReturnLoggerSession(false).Debug(e, "EXCEPTION MESSAGE - {0}", e.InnerException);
                TakeScreenshotAndAddAsTestAttachment(DateTime.Now.ToString(@"dd.MM.yyyy - HH_mm_ss"));
            }
        }

        /// <summary>
        /// Custom FlaUI method to invoke an action on a certain element.
        /// </summary>
        /// <param name="automationElement"> Automation element to be used. </param>
        public static void CustomFlaUIInvoke(AutomationElement automationElement)
        {
            var invokePatern = automationElement.Patterns.Invoke.Pattern;
            Assert.IsNotNull(invokePatern);
            var invokeFired = false;
            var waitHandle = new ManualResetEventSlim(false);
            var registeredEvent = automationElement.RegisterAutomationEvent(invokePatern.EventIds.InvokedEvent, TreeScope.Element, (element, id) =>
            {
                invokeFired = true;
                waitHandle.Set();
            });
            invokePatern.Invoke();
            var waitResult = waitHandle.Wait(TimeSpan.FromSeconds(1));
            Assert.IsNotNull(waitResult);
            ReturnLoggerSession(false).Debug("Perform INKOVE action on the element --- {0}", automationElement);
            registeredEvent.Dispose();
        }

        /// <summary>
        /// Custom FlaUI method to write the text each letter at a time in a certain input element based on the AutomationElement.
        /// </summary>
        /// <param name="inputBoxAutomationElement"> Automation element input box. </param>
        /// <param name="textToSet"> Text to be set. </param>
        public static void CustomFlaUISetText(AutomationElement inputBoxAutomationElement, string textToSet)
        {
            inputBoxAutomationElement.WaitUntilClickable(TimeSpan.FromSeconds(1));
            inputBoxAutomationElement.AsTextBox().Enter(textToSet);
            Thread.Sleep(500);
            inputBoxAutomationElement.Click();
            ReturnLoggerSession(false).Debug("Input Box has the following text set: " + inputBoxAutomationElement.AsTextBox().Properties.Name);
            CustomAssertTwoElementsAreEqual(textToSet, inputBoxAutomationElement.AsTextBox().Properties.Name);
        }

        /// <summary>
        /// Custom FlaUI method to write the text each letter at a time in a certain input element based on the AutomationElement.
        /// </summary>
        /// <param name="inputBoxAutomationElement"> Automation element input box. </param>
        /// <param name="textToSet"> Value to set in the input box. </param>
        public static void CustomFlaUISetTextValue(AutomationElement inputBoxAutomationElement, string textToSet)
        {
            inputBoxAutomationElement.WaitUntilClickable(TimeSpan.FromSeconds(1));
            inputBoxAutomationElement.Focus();
            inputBoxAutomationElement.Click();
            Thread.Sleep(500);
            inputBoxAutomationElement.AsTextBox().Text = textToSet;
            Thread.Sleep(500);
            ReturnLoggerSession(false).Debug("Input Box has the following text set: " + inputBoxAutomationElement.AsTextBox().Text);
            CustomAssertTwoElementsAreEqual(textToSet, inputBoxAutomationElement.AsTextBox().Text);
        }
    }
}
