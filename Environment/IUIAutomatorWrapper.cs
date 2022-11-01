using System;
using System.Drawing;
using System.Collections.Generic;

namespace AdrianD.DagUno.Automation.Environment
{
    /// <summary>
    /// Interface adapting UI automation operations to a specific automation framework.
    /// </summary>
    public interface IUIAutomatorWrapper
    {
        
        //////// ▄▄▄▄▄▄▄ ////////
        //////// SESSION ////////
        //////// ▀▀▀▀▀▀▀ ////////

        /// <summary>
        /// Starts an automation session, creates and initializes any resources required by automation, such as the application's window.
        /// </summary>
        void StartSession();



        //////// ▄▄▄▄▄▄▄▄▄▄▄▄▄ ////////
        //////// CLICK ACTIONS ////////
        //////// ▀▀▀▀▀▀▀▀▀▀▀▀▀ ////////

        /// <summary>
        /// Click action on the element after it has been located using the 'AutomationID'.
        /// </summary>
        /// <param name="automationId"></param>
        /// <param name="visuallyShowTheMouseMoving"></param>
        void Click(string automationId, bool visuallyShowTheMouseMoving = true);

        /// <summary>
        /// Click action using the 'AutomationID' or 'XPathValue' of the element. (Automatic default to the 'XPathValue' if not found by 'AutomationID')
        /// </summary>
        /// <param name="automationId"></param>
        /// <param name="xPath"></param>
        void Click(string automationId, string xPath);

        /// <summary>
        /// Click action on the element after it has been located using the 'XPathValue'.
        /// </summary>
        /// <param name="xPath"></param>
        void ClickByXPath(string xPath);

        /// <summary>
        /// Click action on the element after it has been located using the 'XPathValue' and by a relative path within a container.
        /// </summary>
        /// <param name="containerXPath"></param>
        /// <param name="relativePath"></param>
        void ClickByXPath(string containerXPath, string relativePath);

        /// <summary>
        /// Right click action on the element after it has been located using the 'AutomationID'.
        /// </summary>
        /// <param name="automationId"></param>
        /// <param name="visuallyShowTheMouseMoving"></param>
        /// <param name="righClick"></param>
        void RightClick(string automationId, bool visuallyShowTheMouseMoving = true, bool righClick = true);



        //////// ▄▄▄▄▄▄▄▄▄▄▄▄▄ ////////
        //////// MOUSE ACTIONS ////////
        //////// ▀▀▀▀▀▀▀▀▀▀▀▀▀ ////////

        /// <summary>
        /// Move the mouse pointer relative to the current position and perform a left mouse click at the new position.
        /// </summary>
        /// <param name="relativeX"> This value is added to the X coordinate of the current mouse position to obtain the new desired mouse position. </param>
        /// <param name="relativeY"> This value is added to the Y coordinate of the current mouse position to obtain the new desired mouse position. </param>
        void MouseClick(int relativeX = 0, int relativeY = 0);

        /// <summary>
        /// Move the mouse pointer to the specified point location and perform a left mouse click at the new position.
        /// </summary>
        /// <param name="p"> Point coordinates for the click action. </param>
        void MouseClick(Point p);



        //////// ▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄ ////////
        //////// ELEMENT VALIDATIONS ////////
        //////// ▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀ ////////

        /// <summary>
        /// Helper function to verify if a certain element currently exists in the loaded tree elements.
        /// </summary>
        /// <param name="automationId"> Automation Id value of the element. </param>
        /// <param name="xPath"> (Optional) Xpath value of the element. (default = null) </param>
        /// <returns> Return a boolean value telling wheter the element exists (true) or not (false). </returns>
        bool IsPresent(string automationId, string xPath = null);

        /// <summary>
        /// Assert that the element found using the 'AutomationID' properly exists.
        /// </summary>
        /// <param name="automationId"></param>
        void VerifyElementExists(string automationId);

        /// <summary>
        /// Verify that the element found using the 'AutomationID' is properly 'Enabled' and 'Displayed' (on screen).
        /// </summary>
        /// <param name="automationId"></param>
        void VerifyElementEnabledAndOnScreen(string automationId);

        /// <summary>
        /// Verify that the element found either using the 'AutomationID' or 'XPathValue' is properly 'Enabled' and 'Displayed' (on screen).
        /// </summary>
        /// <param name="automationId"></param>
        /// <param name="xPath"></param>
        void VerifyElementEnabledAndOnScreen(string automationId, string xPath);

        /// <summary>
        /// Verify that the element found either the 'XPathValue' is properly 'Enabled' and 'Displayed' (on screen).
        /// </summary>
        /// <param name="xPath"></param>
        void VerifyElementEnabledAndOnScreenByXpath(string xPath);

        /// <summary>
        /// Verify that a certain list of 'AutomationID' elements are NOT displayed in the UI(not present).
        /// </summary>
        /// <param name="automationIds"></param>
        void VerifyElementsAreNotPresentInTheUI(List<string> automationIds);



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
        void WaitForElement(string automationId);

        /// <summary>
        /// Wait (pause test execution) until a certain element is present in the UI.
        /// </summary>
        /// <remarks>
        /// Will throw an exception if the element is not found in a time frame that's up to the implementation.
        /// </remarks>
        /// <param name="automationId"></param>
        /// <param name="waitUntilEnabled"></param>
        /// <param name="timeSpan"></param>
        void WaitForElement(string automationId, bool waitUntilEnabled, TimeSpan? timeSpan = null);

        /// <summary>
        ///  Wait (pause test execution) until a certain element is present in the UI.
        /// </summary>
        /// <remarks>
        /// Will throw an exception if the element is not found in the given or implementation default timeframe.
        /// </remarks>
        /// <param name="automationId"></param>
        /// <param name="xPath"></param>
        /// <param name="timeSpan"> How long to wait if we don't want to overwrite the default in the implementation. </param>
        void WaitForElement(string automationId, string xPath, TimeSpan? timeSpan = null);

        /// <summary>
        /// Wait (pause test execution) until a certain element is present in the UI.
        /// </summary>
        /// <remarks>
        /// Will throw an exception if the element is not found in the given or implementation default timeframe.
        /// </remarks>
        /// <param name="timeSpan"> How long to wait if we don't want to overwrite the default in the implementation. </param>
        void WaitForElement(string firstElementAutoId, string secondElementAutoId, string thirdElementAutoId, TimeSpan? timeSpan = null);

        /// <summary>
        /// Wait (pause test execution) for as long as a certain element is still present in the UI.
        /// </summary>
        /// <remarks>
        /// Will throw an exception if the element is not found in the given or implementation default timeframe.
        /// </remarks>
        /// <param name="automationId"></param>
        /// <param name="timeSpan"></param>
        void WaitWhileElement(string automationId, TimeSpan? timeSpan = null);

        /// <summary>
        /// Wait (pause test execution) for as long as a certain element is still present in the UI.
        /// </summary>
        /// <remarks>
        /// Will throw an exception if the element is not found in the given or implementation default timeframe.
        /// </remarks>
        /// <param name="xPath"></param>
        void WaitWhileElementByXPath(string xPath);

        /// <summary>
        /// Wait (pause test execution) for as long as a certain element is still present in the UI.
        /// </summary>
        /// <remarks>
        /// Will throw an exception if the element is not found in the given or implementation default timeframe.
        /// </remarks>
        void WaitWhileElementByXPath(string parentAutomationId, string childXPath);



        //////// ▄▄▄▄▄▄▄▄▄▄▄▄▄ ////////
        //////// ELEMENT FOCUS ////////
        //////// ▀▀▀▀▀▀▀▀▀▀▀▀▀ ////////
        
        /// <summary>
        /// Brings an element in focus.
        /// </summary>
        /// <param name="automationId"></param>
        void Focus(string automationId);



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
        void DrawHighlight(string searchInputAutoId, string xPath = null, string colorHex = "#FFFF00", int intMilisec = 50);



        //////// ▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄ ////////
        //////// INPUT BOX SET TEXT/VALUE ////////
        //////// ▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀ ////////

        /// <summary>
        /// Enters the given text in a certain element found either by 'AutomationID' or by 'XPath' value..
        /// </summary>
        /// <param name="automationId"></param>
        /// <param name="xPath"></param>
        /// <param name="text"></param>
        void SetValue(string automationId, string xPath, string text);



        //////// ▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄ ////////
        //////// TEXT BOX ELEMENT GET VALUES ////////
        //////// ▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀ ////////

        /// <summary>
        /// Find a certain element using the 'AutomationID' and return the 'Name' value.
        /// </summary>
        /// <param name="automationId"></param>
        /// <param name="fromProperties"></param>
        /// <returns></returns>
        string GetElementName(string automationId, bool fromProperties = false);

        /// <summary>
        /// Find a certain element using the 'AutomationID' and return the 'Name' value. (Automatic default to the 'XPathValue' if not found by 'AutomationID')
        /// </summary>
        /// <param name="automationId"></param>
        /// <param name="xpath"></param>
        /// <param name="fromProperties"></param>
        /// <returns></returns>
        string GetElementName(string automationId, string xpath, bool fromProperties = false);

        /// <summary>
        /// Find a certain chiled element by using the child index after finding the parent using the 'AutomationID' and return the 'Name' value.
        /// </summary>
        /// <param name="automationId"></param>
        /// <param name="index"></param>
        /// <param name="fromProperties"></param>
        /// <returns></returns>
        string GetChildElementName(string automationId, int index, bool fromProperties = false);

        /// <summary>
        /// Find a certain element using the 'AutomationID' and return the 'Text' value.
        /// </summary>
        /// <param name="automationId"></param>
        /// <returns></returns>
        string GetTextBoxText(string automationId);

        /// <summary>
        /// Find all elements having the 'AutomationID' and return a List of strings with their 'Name' values.
        /// </summary>
        /// <param name="automationId"></param>
        /// <param name="fromProperties"></param>
        /// <returns></returns>
        List<string> GetElementNames(string automationId, bool fromProperties = false);




        //////// ▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄ ////////
        //////// TOGGLE ELEMENT GET STATES ////////
        //////// ▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀ ////////

        /// <summary>
        /// Find a certain element of type 'Toggle' using the 'AutomationID' or 'XpathValue' and return the current 'ToggleState' value as a string.
        /// </summary>
        /// <param name="automationId"></param>
        /// <param name="xpath"></param>
        /// <returns></returns>
        string GetElementToggleStateProperty(string automationId, string xpath = null);

        /// <summary>
        /// Find all elements of type 'Toggle' using a certain 'AutomationID' and return a certain element by index and it's current 'ToggleState' value as a string.
        /// </summary>
        /// <param name="automationId"></param>
        /// <param name="index"></param>
        /// <returns></returns>
        string GetElementToggleStateProperty(string automationId, int index = 0);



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
        string ListControlSelectOption(string automationId, string xPath, string optionValue = null, string optionIndex = null);

        /// <summary>
        /// Verify that a certain List control found either by 'AutomationID' or by 'XPathValue' has the proper values underneath it. 
        /// </summary>
        /// <param name="automationId"></param>
        /// <param name="listOfElementsExpected"></param>
        /// <param name="expectedLength"></param>
        void VerifyListElements(string automationId, List<string> listOfElementsExpected, int expectedLength);



        //////// ▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄ ////////
        //////// COMBO BOX ELEMENT ////////
        //////// ▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀ ////////

        /// <summary>
        /// Find a combo box element using either 'AutomationID' or 'XPathValue' and select an option based on its name value.
        /// </summary>
        /// <param name="automationId"></param>
        /// <param name="xPath"></param>
        /// <param name="value"></param>
        void SelectComboBoxValue(string automationId, string xPath, string value);

        /// <summary>
        /// Find a combo box element using either 'AutomationID' or 'XPathValue' and validate the selected item 'Name' value.
        /// </summary>
        /// <param name="autoId"></param>
        /// <param name="value"></param>
        void VerifyComboBoxSelectedValue(string autoId, string value);

        /// <summary>
        ///  Find a combo box element using 'AutomationID' and validate the selected number of available options and the 'Name' values of all available options.
        /// </summary>
        /// <param name="comboBoxId"></param>
        /// <param name="lengthOfAvailableOptions"></param>
        /// <param name="comboBoxItemsValue"></param>
        void VerifyComboBoxContents(string comboBoxId, int lengthOfAvailableOptions, List<string> comboBoxItemsValue);



        //////// ▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄ ////////
        //////// CHECK BOX ELEMENT ////////
        //////// ▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀ ////////

        /// <summary>
        /// Find a checkbox element using 'AutomationID' and verify that the 'isChecked' value is the expected one.
        /// </summary>
        /// <param name="automationId"></param>
        /// <param name="isChecked"></param>
        void VerifyCheckboxIsChecked(string automationId, bool isChecked = true);

        /// <summary>
        /// Find a checkbox element using 'XPathValue' and verify that the 'isChecked' value is the expected one.
        /// </summary>
        /// <param name="xPath"></param>
        /// <param name="isChecked"></param>
        void VerifyCheckboxIsCheckedByXPath(string xPath, bool isChecked = true);

        /// <summary>
        /// Find a checkbox element using 'AutomationID' and verify that the 'isEnabled' value is the expected one.
        /// </summary>
        /// <param name="automationId"></param>
        /// <param name="isEnabled"></param>
        void VerifyCheckboxIsEnabled(string automationId, bool isEnabled = true);

        /// <summary>
        /// Find a checkbox element using 'XPathValue' and verify that the 'isEnabled' value is the expected one.
        /// </summary>
        /// <param name="xPath"></param>
        /// <param name="isEnabled"></param>
        void VerifyCheckboxIsEnabledByXPath(string xPath, bool isEnabled = true);



        //////// ▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄ ////////
        //////// CUSTOM CHILDREN AND DESCENDANTS METHODS ////////
        //////// ▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀ ////////

        /// <summary>
        /// Verify that a certain element found by 'AutomationID' has the proper number of descendant elements.
        /// </summary>
        /// <param name="automationId"></param>
        /// <param name="expectedCount"></param>
        /// <param name="customErrorMessage"></param>
        void VerifyDescendantsCount(string automationId, int expectedCount, string customErrorMessage = null);

        /// <summary>
        /// Verify that a certain element found by 'AutomationId' has the proper number of descendant elements of a certain type only.
        /// </summary>
        /// <param name="automationId"></param>
        /// <param name="controlType"></param>
        /// <param name="expectedCount"></param>
        /// <param name="customErrorMessage"></param>
        void VerifyDescendantsCountFromParentElementAndByControlType(string automationId, string controlType, int expectedCount, string customErrorMessage = null);



        //////// ▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄ ////////
        //////// ELEMENT BOUNDING VALUES ////////
        //////// ▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀ ////////

        /// <summary>
        /// Returns the bounding rectangle of the element to be found by its automation id.
        /// </summary>
        /// <param name="automationId"></param>
        /// <returns></returns>
        Rectangle GetElementBoundingRectangle(string automationId);

        /// <summary>
        /// Returns the bounding rectangle of the element to be found by index from a list of elements with the same automation ID.
        /// </summary>
        /// <param name="automationId"> Automation ID of the elements. </param>
        /// <param name="index"> What index is searched out of the list. </param>
        /// <returns></returns>
        Rectangle GetElementBoundingRectangle(string automationId, int index);

    }
}
