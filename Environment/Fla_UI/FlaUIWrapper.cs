using System;
using System.Linq;
using System.Drawing;
using System.Collections.Generic;
using NUnit.Framework;
using FlaUI.Core.Input;
using FlaUI.Core.Definitions;
using FlaUI.Core.AutomationElements;
using ComboBox = FlaUI.Core.AutomationElements.ComboBox;
using static AdrianD.DagUno.Automation.Environment.LoggerUtils;
using static AdrianD.DagUno.Automation.Environment.Fla_UI.CustomFlaUIControls;
using static AdrianD.DagUno.Automation.Environment.Fla_UI.CustomFlaUIAssertions;
using static AdrianD.DagUno.Automation.Environment.Fla_UI.AutomationWindowCreator;
using static AdrianD.DagUno.Automation.Environment.Fla_UI.CustomFlaUIFindElements;
using static AdrianD.DagUno.Automation.Environment.Fla_UI.CustomFlaUIWaitForElements;
using static AdrianD.DagUno.Automation.Environment.CustomAssertions.Assertions.CustomAssertions;

namespace AdrianD.DagUno.Automation.Environment.Fla_UI
{
    /// <summary>
    /// FlaUI specific implementation of IUIAutomatorWrapper
    /// </summary>
    class FlaUIWrapper : IUIAutomatorWrapper
    {
        // Window element to be used
        private Window FlaUIW;



        //////// ▄▄▄▄▄▄▄ ////////
        //////// SESSION ////////
        //////// ▀▀▀▀▀▀▀ ////////

        /// <summary>
        /// Starts an automation session, creates and initializes any resources required by automation, such as the application's window.
        /// </summary>
        public void StartSession()
        {
            FlaUIW = FlaUIReturnChromeApplicationSession();
            Mouse.MovePixelsPerMillisecond = Convert.ToDouble(Configs.MouseMovePixelsPerMillisecond_restOfTheApp);
        }



        //////// ▄▄▄▄▄▄▄▄▄▄▄▄▄ ////////
        //////// CLICK ACTIONS ////////
        //////// ▀▀▀▀▀▀▀▀▀▀▀▀▀ ////////

        /// <summary>
        /// Click action on the element after it has been located using the 'AutomationID'.
        /// </summary>
        /// <param name="automationId"></param>
        /// <param name="visuallyShowTheMouseMoving"></param>
        public void Click(string automationId, bool visuallyShowTheMouseMoving = true)
        {
            CustomFlaUIClick(ReturnFoundElement(FlaUIW, automationId));
        }

        /// <summary>
        /// Click action using the 'AutomationID' or 'XPathValue' of the element. (Automatic default to the 'XPathValue' if not found by 'AutomationID')
        /// </summary>
        /// <param name="automationId"></param>
        /// <param name="xPath"></param>
        public void Click(string automationId, string xPath)
        {
            CustomFlaUIClick(ReturnFoundElement(FlaUIW, automationId, xPath));
        }

        /// <summary>
        /// Click action on the element after it has been located using the 'XPathValue'.
        /// </summary>
        /// <param name="xPath"></param>
        public void ClickByXPath(string xPath)
        {
            CustomFlaUIClick(FlaUIW.FindFirstByXPath(xPath));
        }

        /// <summary>
        /// Click action on the element after it has been located using the 'XPathValue' and by a relative path within a container.
        /// </summary>
        /// <param name="xPath"></param>
        /// <param name="relativePath"></param>
        public void ClickByXPath(string xPath, string relativePath)
        {
            CustomFlaUIClick(FlaUIW.FindFirstByXPath(xPath).FindFirstByXPath(relativePath));
        }

        /// <summary>
        /// Right click action on the element after it has been located using the 'AutomationID'.
        /// </summary>
        /// <param name="automationId"></param>
        /// <param name="visuallyShowTheMouseMoving"></param>
        /// <param name="rightClick"></param>
        public void RightClick(string automationId, bool visuallyShowTheMouseMoving = true, bool rightClick = true)
        {
            CustomFlaUIClick(ReturnFoundElement(FlaUIW, automationId), visuallyShowTheMouseMoving, rightClick);
        }



        //////// ▄▄▄▄▄▄▄▄▄▄▄▄▄ ////////
        //////// MOUSE ACTIONS ////////
        //////// ▀▀▀▀▀▀▀▀▀▀▀▀▀ ////////

        /// <summary>
        /// Move the mouse pointer relative to the current position and perform a left mouse click at the new position.
        /// </summary>
        /// <param name="relativeX"></param>
        /// <param name="relativeY"></param>
        public void MouseClick(int relativeX = 0, int relativeY = 0)
        {
            Mouse.MoveTo(Mouse.Position.X + relativeX, Mouse.Position.Y + relativeY);
            Mouse.Click();
        }

        /// <summary>
        /// Move the mouse pointer to the specified point location and perform a left mouse click at the new position.
        /// </summary>
        /// <param name="p"></param>
        public void MouseClick(Point p)
        {
            Mouse.MoveTo(p.X, p.Y);
            Mouse.Click();
        }



        //////// ▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄ ////////
        //////// ELEMENT VALIDATIONS ////////
        //////// ▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀ ////////

        /// <summary>
        /// Helper function to verify if a certain element currently exists in the loaded tree elements.
        /// </summary>
        /// <param name="automationId"> Automation Id value of the element. </param>
        /// <param name="xPath"> (Optional) Xpath value of the element. (default = null) </param>
        /// <returns> Return a boolean value telling wheter the element exists (true) or not (false). </returns>
        public bool IsPresent(string automationId, string xPath = null)
        {
            try
            {
                if (ReturnFoundElement(FlaUIW, automationId, xPath) != null)
                    return true;
            }
            catch
            {
                return false;
            }
            return false;
        }

        /// <summary>
        /// Helper function to verify if a certain element currently exists in the loaded tree elements, the difference is that it starts from a parent element downwards.
        /// </summary>
        /// <param name="parentEle">Parent AutomationElemenet to start from.</param>
        /// <param name="automationId"> Automation Id value of the element. </param>
        /// <param name="xPath"> (Optional) Xpath value of the element. (default = null) </param>
        /// <returns> Return a boolean value telling wheter the element exists (true) or not (false). </returns>
        public bool IsPresent(AutomationElement parentEle, string automationId, string xPath = null)
        {
            try
            {
                if (automationId != null)
                    parentEle.FindFirstDescendant(cf => cf.ByAutomationId(automationId)).DrawHighlight(true, Color.Red, TimeSpan.FromMilliseconds(100));
                if (xPath != null)
                    parentEle.FindFirstByXPath(xPath).DrawHighlight(true, Color.Red, TimeSpan.FromMilliseconds(100));
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Assert that the element found using the 'AutomationID' properly exists.
        /// </summary>
        /// <param name="automationId"></param>
        public void VerifyElementExists(string automationId)
        {
            Assert.IsNotNull(ReturnFoundElement(FlaUIW, automationId));
        }

        /// <summary>
        /// Verify that the element found using the 'AutomationID' is properly 'Enabled' and 'Displayed' (on screen).
        /// </summary>
        /// <param name="automationId"></param>
        public void VerifyElementEnabledAndOnScreen(string automationId)
        {
            CustomAssertElementExistsAndIsEnabledNotOffscreen(FlaUIW.FindFirstDescendant(cf => cf.ByAutomationId(automationId)));
        }

        /// <summary>
        /// Verify that the element found either using the 'AutomationID' or 'XPathValue' is properly 'Enabled' and 'Displayed' (on screen).
        /// </summary>
        /// <param name="automationId"></param>
        /// <param name="xPath"></param>
        public void VerifyElementEnabledAndOnScreen(string automationId, string xPath)
        {
            CustomAssertElementExistsAndIsEnabledNotOffscreen(ReturnFoundElement(FlaUIW, automationId, xPath));
        }

        /// <summary>
        /// Verify that the element found either the 'XPathValue' is properly 'Enabled' and 'Displayed' (on screen).
        /// </summary>
        /// <param name="xPath"></param>
        public void VerifyElementEnabledAndOnScreenByXpath(string xPath)
        {
            CustomAssertElementExistsAndIsEnabledNotOffscreen(FlaUIW.FindFirstByXPath(xPath));
        }

        /// <summary>
        /// Verify that a certain list of 'AutomationID' elements are NOT displayed in the UI (not present).
        /// </summary>
        /// <param name="automationIds"></param>
        public void VerifyElementsAreNotPresentInTheUI(List<string> automationIds)
        {
            automationIds.ForEach(id =>
            {
                try
                {
                    CustomAssertElementDoesNotExist(ReturnFoundElement(FlaUIW, id));
                }
                catch (Exception e) { ReturnLoggerSession(false).Debug(e.Message); throw e; }
            });
        }



        //////// ▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄ ////////
        //////// ELEMENT WAITING ////////
        //////// ▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀ ////////

        /// <summary>
        /// Wait (pause test execution) until a certain element is present in the UI.
        /// </summary>
        /// <remarks>
        /// Will throw an exception if the element is not found in a time frame that's up to the implementation.
        /// </remarks>
        /// <param name="automationId"></param>
        public void WaitForElement(string automationId)
        {
            WaitUntilElementIsPresent(FlaUIW, automationId);
        }

        /// <summary>
        /// Wait (pause test execution) until a certain element is present in the UI.
        /// </summary>
        /// <remarks>
        /// Will throw an exception if the element is not found in a time frame that's up to the implementation.
        /// </remarks>
        /// <param name="automationId"></param>
        /// <param name="waitUntilEnabled"></param>
        /// <param name="timeSpan"></param>
        public void WaitForElement(string automationId, bool waitUntilEnabled, TimeSpan? timeSpan = null)
        {
            WaitUntilElementIsPresentAndIsEnabled(FlaUIW, automationId, timeSpan);
        }

        /// <summary>
        ///  Wait (pause test execution) until a certain element is present in the UI.
        /// </summary>
        /// <remarks>
        /// Will throw an exception if the element is not found in the given or implementation default timeframe.
        /// </remarks>
        /// <param name="automationId"></param>
        /// <param name="xPath"></param>
        /// <param name="timeSpan"></param>
        public void WaitForElement(string automationId, string xPath, TimeSpan? timeSpan = null)
        {
            WaitUntilElementIsPresent(FlaUIW, automationId, xPath, timeSpan);
        }

        /// <summary>
        /// Wait (pause test execution) until a certain element is present in the UI.
        /// </summary>
        /// <remarks>
        /// Will throw an exception if the element is not found in the given or implementation default timeframe.
        /// </remarks>
        /// <param name="firstElementAutoId"></param>
        /// <param name="secondElementAutoId"></param>
        /// <param name="thirdElementAutoId"></param>
        /// <param name="timeSpan"></param>
        public void WaitForElement(string firstElementAutoId, string secondElementAutoId, string thirdElementAutoId, TimeSpan? timeSpan = null)
        {
            WaitUntilElementIsPresent(FlaUIW, firstElementAutoId, secondElementAutoId, thirdElementAutoId, timeSpan);
        }

        /// <summary>
        /// Wait (pause test execution) for as long as a certain element is still present in the UI.
        /// </summary>
        /// <remarks>
        /// Will throw an exception if the element is not found in the given or implementation default timeframe.
        /// </remarks>
        /// <param name="automationId"></param>
        /// <param name="timeSpan"></param>
        public void WaitWhileElement(string automationId, TimeSpan? timeSpan = null)
        {
            WaitWhileElementIsPresent(FlaUIW, automationId, timeSpan: TimeSpan.FromSeconds(10));
        }

        /// <summary>
        /// Wait (pause test execution) for as long as a certain element is still present in the UI.
        /// </summary>
        /// <remarks>
        /// Will throw an exception if the element is not found in the given or implementation default timeframe.
        /// </remarks>
        /// <param name="xPath"></param>
        public void WaitWhileElementByXPath(string xPath)
        {
            WaitWhileElementIsPresent(FlaUIW, null, xPath: xPath, timeSpan: TimeSpan.FromSeconds(10));
        }

        /// <summary>
        /// Wait (pause test execution) for as long as a certain element is still present in the UI.
        /// </summary>
        /// <remarks>
        /// Will throw an exception if the element is not found in the given or implementation default timeframe.
        /// </remarks>
        public void WaitWhileElementByXPath(string parentAutomationId, string childXPath)
        {
            WaitWhileElementIsPresent(ReturnFoundElementByParentIdThenChildXpath(FlaUIW, parentAutomationId, childXPath));
        }



        //////// ▄▄▄▄▄▄▄▄▄▄▄▄▄ ////////
        //////// ELEMENT FOCUS ////////
        //////// ▀▀▀▀▀▀▀▀▀▀▀▀▀ ////////

        public void Focus(string automationId)
        {
            FlaUIW.FindFirstDescendant(cf => cf.ByAutomationId(automationId)).Focus();
        }



        //////// ▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄ ////////
        //////// ELEMENT HIGHLIGHT ////////
        //////// ▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀ ////////

        /// <summary>
        /// Draw a highlight over a certain element found either by 'AutomationID' or by 'XPath' value.
        /// </summary>
        /// <param name="searchInputAutoId"></param>
        /// <param name="xPath"></param>
        /// <param name="colorHex"></param>
        /// <param name="intMilisec"></param>
        public void DrawHighlight(string searchInputAutoId, string xPath = null, string colorHex = "#FFFF00", int intMilisec = 50)
        {
            ReturnFoundElement(FlaUIW, searchInputAutoId, xPath).DrawHighlight(true, ColorTranslator.FromHtml(colorHex), TimeSpan.FromMilliseconds(intMilisec));
        }



        //////// ▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄ ////////
        //////// INPUT BOX SET TEXT/VALUE ////////
        //////// ▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀ ////////

        /// <summary>
        /// Enters the given text in a certain element found either by 'AutomationID' or by 'XPath' value..
        /// </summary>
        /// <param name="automationId"></param>
        /// <param name="xPath"></param>
        /// <param name="text"></param>
        public void SetValue(string automationId, string xPath, string text)
        {
            CustomFlaUISetTextValue(ReturnFoundElement(FlaUIW, automationId, xPath), text);
        }



        //////// ▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄ ////////
        //////// TEXT BOX ELEMENT GET VALUES ////////
        //////// ▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀ ////////

        /// <summary>
        /// Find a certain element using the 'AutomationID' and return the 'Name' value.
        /// </summary>
        /// <param name="automationId"></param>
        /// <param name="fromProperties"></param>
        /// <returns></returns>
        public string GetElementName(string automationId, bool fromProperties = false)
        {
            try
            {
                if (fromProperties)
                {
                    return ReturnFoundElement(FlaUIW, automationId).Properties.Name;
                }
                return ReturnFoundElement(FlaUIW, automationId).Name;
            }
            catch
            {
                ReturnLoggerSession(false).Debug(string.Format("FAILED --- Could not find the needed element by id '{0}'", automationId));
                return null;
            }
        }

        /// <summary>
        /// Find a certain element using the 'AutomationID' and return the 'Name' value. (Automatic default to the 'XPathValue' if not found by 'AutomationID')
        /// </summary>
        /// <param name="automationId"></param>
        /// <param name="xpath"></param>
        /// <param name="fromProperties"></param>
        /// <returns></returns>
        public string GetElementName(string automationId, string xpath, bool fromProperties = false)
        {
            try
            {
                if (fromProperties)
                {
                    return ReturnFoundElement(FlaUIW, automationId, xpath).Properties.Name;
                }
                return ReturnFoundElement(FlaUIW, automationId, xpath).Name;
            }
            catch
            {
                ReturnLoggerSession(false).Debug(string.Format("FAILED --- Could not find the needed element by XPath '{0}'", xpath));
                return null;
            }
        }

        /// <summary>
        /// Find a certain chiled element by using the child index after finding the parent using the 'AutomationID' and return the 'Name' value.
        /// </summary>
        /// <param name="automationId"></param>
        /// <param name="index"></param>
        /// <param name="fromProperties"></param>
        /// <returns></returns>
        public string GetChildElementName(string automationId, int index, bool fromProperties = false)
        {
            try
            {
                if (fromProperties)
                {
                    return ReturnFoundElement(FlaUIW, automationId).FindChildAt(index, cf => cf.ByControlType(ControlType.Text)).Properties.Name; ; 
                }
                return ReturnFoundElement(FlaUIW, automationId).FindChildAt(index, cf => cf.ByControlType(ControlType.Text)).Name;
            }
            catch
            {
                ReturnLoggerSession(false).Debug(string.Format("FAILED --- Could not find the '{0}' child 'text' element of the element id '{1}'.", index, automationId));
                return null;
            }
        }

        /// <summary>
        /// Find a certain element using the 'AutomationID' and return the 'Text' value.
        /// </summary>
        /// <param name="automationId"></param>
        /// <param name="fromProperties"></param>
        /// <returns></returns>
        public string GetTextBoxText(string automationId)
        {
            try
            {
                return ReturnFoundElement(FlaUIW, automationId).AsTextBox().Text;
            }
            catch
            {
                ReturnLoggerSession(false).Debug(string.Format("FAILED --- Could not find the needed element by id '{0}'", automationId));
                return null;
            }
        }

        /// <summary>
        /// Find all elements having the 'AutomationID' and return a List of strings with their 'Name' values.
        /// </summary>
        /// <param name="automationId"></param>
        /// <param name="fromProperties"></param>
        /// <returns></returns>
        public List<string> GetElementNames(string automationId, bool fromProperties = false)
        {
            List<string> listOfNames = new List<string>() { };
            try
            {
                if (fromProperties)
                {
                    ReturnAllFoundElements(FlaUIW, automationId).ForEach(e => listOfNames.Add(e.Properties.Name));
                    return listOfNames;
                }
                ReturnAllFoundElements(FlaUIW, automationId).ForEach(e => listOfNames.Add(e.Name));
                return listOfNames;
            }
            catch
            {
                ReturnLoggerSession(false).Debug(string.Format("FAILED --- Could not find even one element using the id '{0}'", automationId));
                return null;
            }
        }



        //////// ▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄ ////////
        //////// TOGGLE ELEMENT GET STATES ////////
        //////// ▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀ ////////

        /// <summary>
        /// Find a certain element of type 'Toggle' using the 'AutomationID' or 'XpathValue' and return the current 'ToggleState' value as a string.
        /// </summary>
        /// <param name="automationId"></param>
        /// <param name="xPath"></param>
        /// <returns></returns>
        public string GetElementToggleStateProperty(string automationId, string xPath = null)
        {
            if (xPath == null)
                return ReturnFoundElement(FlaUIW, automationId).Patterns.Toggle.Pattern.ToggleState.ToString();
            else
                return ReturnFoundElement(FlaUIW, null, xPath).Patterns.Toggle.Pattern.ToggleState.ToString();
        }

        /// <summary>
        /// Find all elements of type 'Toggle' using a certain 'AutomationID' and return a certain element by index and it's current 'ToggleState' value as a string.
        /// </summary>
        /// <param name="automationId"></param>
        /// <param name="index"></param>
        /// <returns></returns>
        public string GetElementToggleStateProperty(string automationId, int index)
        {
            return ReturnAllFoundElements(FlaUIW, automationId)[index].Patterns.Toggle.Pattern.ToggleState.ToString();
        }



        //////// ▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄ ////////
        //////// SELECT/LIST ELEMENT ////////
        //////// ▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀ ////////

        /// <summary>
        /// Choose a certain value (either by 'ValueName' or by 'Index') for a select control found either by 'AutomationID' or by 'XPathValue' and return the 'Selected option's name'.
        /// </summary>
        /// <param name="automationId"></param>
        /// <param name="xPath"></param>
        /// <param name="optionValue"></param>
        /// <param name="optionIndex"></param>
        /// <returns></returns>
        public string ListControlSelectOption(string automationId, string xPath, string optionValue = null, string optionIndex = null)
        {
            try
            {
                if (optionValue != null)
                {
                    ReturnFoundElement(FlaUIW, automationId, xPath).AsListBox().Select(optionValue);
                    ReturnFoundElement(FlaUIW, automationId, xPath).FindAllChildren().FirstOrDefault(x => x.Name == optionValue).Patterns.ScrollItem.Pattern.ScrollIntoView();
                    ReturnFoundElement(FlaUIW, automationId, xPath).FindAllChildren().FirstOrDefault(x => x.Name == optionValue).Click();
                    ReturnLoggerSession(false).Debug(string.Format("Select the List option named '{0}'.", optionValue));
                }
                if (optionIndex != null)
                {
                    var result = 0;
                    try
                    {
                        result = Convert.ToInt32(optionIndex);
                    }
                    catch (OverflowException)
                    {
                        ReturnLoggerSession(false).Debug(string.Format("{0} is outside the range of the Int32 type.", optionIndex));
                    }
                    catch (FormatException)
                    {
                        ReturnLoggerSession(false).Debug(string.Format("The {0} value '{1}' is not in a recognizable format.", optionIndex.GetType().Name, optionIndex));
                    }
                    ReturnFoundElement(FlaUIW, automationId, xPath).AsListBox().Select(result);
                    ReturnFoundElement(FlaUIW, automationId, xPath).FindAllChildren()[result].Patterns.ScrollItem.Pattern.ScrollIntoView();
                    ReturnFoundElement(FlaUIW, automationId, xPath).FindAllChildren()[result].Click();
                }
                string elementName = ReturnFoundElement(FlaUIW, automationId).AsListBox().SelectedItem.Name.ToString(); 
                ReturnLoggerSession(false).Debug(string.Format("Select the List option named '{0}'.", elementName));
                return elementName;
            }
            catch
            {
                ReturnLoggerSession(false).Debug(string.Format("FAILED --- Could not find the needed element by id '{0}'", automationId));
                return null;
            }
        }

        /// <summary>
        /// Verify that a certain List control found either by 'AutomationID' or by 'XPathValue' has the proper values underneath it.
        /// </summary>
        /// <param name="automationId"></param>
        /// <param name="listOfElementsExpected"></param>
        /// <param name="expectedLength"></param>
        public void VerifyListElements(string automationId, List<string> listOfElementsExpected, int expectedLength)
        {
            AutomationElement listOfAvailableParameters = ReturnFoundElement(FlaUIW, automationId);
            var listOfElementsInTheApplicaiton = listOfAvailableParameters.FindAllChildren(FlaUIW.Automation.ConditionFactory.ByControlType(ControlType.ListItem));
            try
            {
                CustomAssertTwoElementsAreEqual(expectedLength, listOfElementsInTheApplicaiton.Length);
            }
            catch
            {
                ReturnLoggerSession(false).
                    Debug(string.Format("FAILED --- Expected list element lenght of '{0}' but found '{1}'", expectedLength, listOfElementsInTheApplicaiton.Length));
            }
            try
            {

                int i = 0;
                foreach (AutomationElement ele in listOfElementsInTheApplicaiton)
                {
                    ele.Focus();
                    ReturnLoggerSession(false).Debug(ele.FindAllDescendants(cf => cf.ByControlType(ControlType.Text))[0].Name);
                    CustomAssertTwoElementsAreEqual(listOfElementsExpected[i], ele.FindAllDescendants(cf => cf.ByControlType(ControlType.Text))[0].Name);
                    i++;
                }
            }
            catch (Exception e)
            {
                ReturnLoggerSession(false).Debug(e.Message);
            }
        }



        //////// ▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄ ////////
        //////// COMBO BOX ELEMENT ////////
        //////// ▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀ ////////

        /// <summary>
        /// Find a combo box element using either 'AutomationID' or 'XPathValue' and select an option based on its name value.
        /// </summary>
        /// <param name="automationId"></param>
        /// <param name="xPath"></param>
        /// <param name="value"></param>
        public void SelectComboBoxValue(string automationId, string xPath, string value)
        {
            ComboBox neededComboBox = ReturnFoundElement(FlaUIW, automationId, xPath).AsComboBox();
            string usedItemProperty;
            foreach (var item in neededComboBox.Items)
            {
                if (item.Patterns.ScrollItem.IsSupported)
                    item.Patterns.ScrollItem.Pattern.ScrollIntoView();
                usedItemProperty = (item.Text.Length == 0) ? item.Name : item.Text;
                if (usedItemProperty == value)
                {
                    item.DrawHighlight(true, Color.Green, TimeSpan.FromMilliseconds(150));
                    item.Select();
                    break;
                }
                item.DrawHighlight(true, Color.BlanchedAlmond, TimeSpan.FromMilliseconds(150));
            }
            neededComboBox.Collapse();
        }

        /// <summary>
        /// Find a combo box element using either 'AutomationID' or 'XPathValue' and validate the selected item 'Name' value.
        /// </summary>
        /// <param name="autoId"></param>
        /// <param name="value"></param>
        public void VerifyComboBoxSelectedValue(string automationId, string value)
        {
            var neededComboBox = FlaUIW.FindFirstDescendant(automationId).AsComboBox();
            string usedItemProperty;
            foreach (var item in neededComboBox.Items)
            {
                if (item.Patterns.ScrollItem.IsSupported)
                    item.Patterns.ScrollItem.Pattern.ScrollIntoView();
                usedItemProperty = (item.Text.Length == 0) ? item.Name : item.Text;
                if (usedItemProperty == value)
                {
                    item.DrawHighlight(true, System.Drawing.Color.Green, TimeSpan.FromMilliseconds(150));
                    CustomAssertTwoElementsAreEqual(item.IsSelected, true);
                    CustomAssertTwoElementsAreEqual(value, usedItemProperty);
                    break;
                }
            }
            neededComboBox.Collapse();
        }

        /// <summary>
        /// Find a combo box element using 'AutomationID' and validate the selected number of available options and the 'Name' values of all available options.
        /// </summary>
        /// <param name="comboBoxId"></param>
        /// <param name="lengthOfAvailableOptions"></param>
        /// <param name="comboBoxItemsValue"></param>
        public void VerifyComboBoxContents(string automationId, int lengthOfAvailableOptions, List<string> comboBoxItemsValue)
        {
            ComboBox comboBox = FlaUIW.FindFirstDescendant(automationId).AsComboBox();

            comboBox.Expand();
            WaitUntilElementIsPresent(comboBox.FindFirstChild(cf => cf.ByControlType(ControlType.ListItem)));

            List<AutomationElement> comboBoxElements = comboBox.FindAllDescendants(cf => cf.ByControlType(ControlType.Text)).ToList();
            CustomAssertTwoElementsAreEqual(lengthOfAvailableOptions, comboBox.Items.Length);

            foreach (AutomationElement cbe in comboBoxElements)
            {
                CustomAssertTwoElementsAreEqual(comboBoxItemsValue[comboBoxElements.IndexOf(cbe)], cbe.Properties.Name);
            }

            comboBox.Collapse();
        }



        //////// ▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄ ////////
        //////// CHECK BOX ELEMENT ////////
        //////// ▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀ ////////

        /// <summary>
        /// Find a checkbox element using 'AutomationID' and verify that the 'isChecked' value is the expected one.
        /// </summary>
        /// <param name="automationId"></param>
        /// <param name="isChecked"></param>
        public void VerifyCheckboxIsChecked(string automationId, bool isChecked = true)
        {
            Assert.AreEqual(ReturnFoundElement(FlaUIW, automationId).AsCheckBox().IsChecked, isChecked);
        }

        /// <summary>
        /// Find a checkbox element using 'AutomationID' and verify that the 'isEnabled' value is the expected one.
        /// </summary>
        /// <param name="automationId"></param>
        /// <param name="isEnabled"></param>
        public void VerifyCheckboxIsEnabled(string automationId, bool isEnabled = true)
        {
            Assert.AreEqual(ReturnFoundElement(FlaUIW, automationId).AsCheckBox().IsEnabled, isEnabled);
        }

        /// <summary>
        /// Find a checkbox element using 'XPathValue' and verify that the 'isChecked' value is the expected one.
        /// </summary>
        /// <param name="xPath"></param>
        /// <param name="isChecked"></param>
        public void VerifyCheckboxIsCheckedByXPath(string xPath, bool isChecked = true)
        {
            Assert.AreEqual(FlaUIW.FindFirstByXPath(xPath).AsCheckBox().IsChecked, isChecked);
        }

        /// <summary>
        /// Find a checkbox element using 'XPathValue' and verify that the 'isEnabled' value is the expected one.
        /// </summary>
        /// <param name="xPath"></param>
        /// <param name="isEnabled"></param>
        public void VerifyCheckboxIsEnabledByXPath(string xPath, bool isEnabled = true)
        {
            Assert.AreEqual(FlaUIW.FindFirstByXPath(xPath).AsCheckBox().IsEnabled, isEnabled);
        }



        //////// ▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄ ////////
        //////// CUSTOM CHILDREN AND DESCENDANTS METHODS ////////
        //////// ▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀ ////////
  
        /// <summary>
        /// Verify that a certain element found by 'AutomationID' has the proper number of descendant elements.
        /// </summary>
        /// <param name="automationId"></param>
        /// <param name="expectedCount"></param>
        /// <param name="customErrorMessage"></param>
        public void VerifyDescendantsCount(string automationId, int expectedCount, string customErrorMessage = null)
        {
            int elementCount = FlaUIW.FindAllDescendants(cf => cf.ByAutomationId(automationId)).Length;
            CustomAssertIsTrue(elementCount == expectedCount,
                String.Format("{0} - Verified descendants count - EXPECTED: ({1}) and FOUND: ({2}).",
                customErrorMessage, expectedCount, elementCount));
        }

        /// <summary>
        /// Verify that a certain element found by 'AutomationId' has the proper number of descendant elements of a certain type only.
        /// </summary>
        /// <param name="automationId"></param>
        /// <param name="controlType"></param>
        /// <param name="expectedCount"></param>
        /// <param name="customErrorMessage"></param>
        public void VerifyDescendantsCountFromParentElementAndByControlType(string automationId, string controlType, int expectedCount, string customErrorMessage = null)
        {
            AutomationElement parentEle = FlaUIW.FindFirstDescendant(automationId);
            ControlType ct; Enum.TryParse(controlType, out ct);
            ReturnLoggerSession(false).Debug(string.Format("Searching for elements of ControlType '{0}'.", ct));
            int elementCount = parentEle.FindAllDescendants(cf => cf.ByControlType(ct)).Length;
            CustomAssertIsTrue(elementCount == expectedCount,
                string.Format("{0} - Verified count for elements of type '{1}' - EXPECTED: ({2}) and FOUND: ({3}).",
                customErrorMessage, controlType, expectedCount, elementCount));
        }



        //////// ▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄ ////////
        //////// ELEMENT BOUNDING VALUES ////////
        //////// ▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀ ////////

        /// <summary>
        /// Returns the bounding rectangle of an element found by 'AutomationID'.
        /// </summary>
        /// <param name="automationId"></param>
        /// <returns></returns>
        public Rectangle GetElementBoundingRectangle(string automationId)
        {
            return ReturnFoundElement(FlaUIW, automationId).Properties.BoundingRectangle.Value;
        }

        /// <summary>
        /// Returns the bounding rectangle of the element to be found by index from a list of elements with the same 'AutomationID'.
        /// </summary>
        /// <param name="automationId"></param>
        /// <param name="index"></param>
        /// <returns></returns>
        public Rectangle GetElementBoundingRectangle(string automationId, int index)
        {
            return ReturnAllFoundElements(FlaUIW, automationId)[index].Properties.BoundingRectangle.Value;
        }

    }
}
