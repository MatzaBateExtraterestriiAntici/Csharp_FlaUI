using System;
using System.Collections.Generic;
using AdrianD.DagUno.Automation.Environment;
using static AdrianD.DagUno.Automation.DagUno.CalculationsPage.CalculationsPageRepository;
using static AdrianD.DagUno.Automation.Environment.CustomAssertions.Assertions.CustomAssertions;

namespace AdrianD.DagUno.Automation.DagUno.CalculationsPage
{
    class CalculationsPageMethods
    {
        // Calculations Page repository
        private readonly MainControls calcPageMainControls = new MainControls();

        // FlaUI Automation window
        private readonly IUIAutomatorWrapper automator;

        /// <summary>
        /// Initialize the FlaUI Window element.
        /// </summary>
        /// <param name="automator"> FlaUI Core Window element. </param>
        public CalculationsPageMethods(IUIAutomatorWrapper automator)
        {
            this.automator = automator;
        }

        /// <summary>
        /// Go to the Calculations page.
        /// </summary>
        private void GoToTheCalculationsPage()
        {
            // Ensure that the 'Degrees Celsius' input box exists
            automator.WaitForElement("calculations");
            // Go to the CALCULATIONS page
            automator.Click("calculations");

            // Ensure that the 'Degrees Celsius' input box exists
            automator.WaitForElement(calcPageMainControls.InputBoxDegreesCelsius["AutomationID"], true, TimeSpan.FromSeconds(5));
            automator.VerifyElementExists(calcPageMainControls.InputBoxDegreesCelsius["AutomationID"]);
        }

        /// <summary>
        /// Helper method for the convertions.
        /// </summary>
        /// <param name="inputBoxConvertFromAutoId"></param>
        /// <param name="valueConvertFrom"></param>
        /// <param name="buttonConvertXPath"></param>
        /// <param name="textBoxConvertToAutoId"></param>
        /// <param name="valueConvertedTo"></param>
        private void PerformAConversionByType(string inputBoxConvertFromAutoId, string valueConvertFrom, string buttonConvertXPath, string textBoxConvertToAutoId, string valueConvertedTo)
        {
            // Focus on the input box element
            automator.Focus(inputBoxConvertFromAutoId);
            // Set a text value in the 'From' input box
            automator.SetValue(inputBoxConvertFromAutoId, null, valueConvertFrom);
            // Click on the button for converting
            automator.ClickByXPath(buttonConvertXPath);
            // Verify that the text box for the 'To' convertion result exists and has the proper value
            automator.VerifyElementExists(textBoxConvertToAutoId);
            CustomAssertTwoElementsAreEqual(valueConvertedTo, automator.GetChildElementName(textBoxConvertToAutoId, 0));
        }

        /// <summary>
        /// Use the cities select control on the page.
        /// </summary>
        public void SelectControlCitiesTests()
        {
            GoToTheCalculationsPage();

            // Focus on the input box element
            automator.Focus(calcPageMainControls.SelectControlForCities["AutomationID"]);
            
            string selectedOption;
            List<string> listOfOptions = new List<string> { "Kabul", "Bogota (Columbia)", "Edmonton", "Tokyo", "Cabot Cove" };
            // For each entry in the list of options select and verify that the proper selected option is displayed
            listOfOptions.ForEach(name =>
            {
                // Select a value in the Cities select control
                selectedOption = automator.ListControlSelectOption(calcPageMainControls.SelectControlForCities["AutomationID"], null, name);
                CustomAssertTwoElementsAreEqual(name, selectedOption);
            });

            // Verify the select option by index
            selectedOption = automator.ListControlSelectOption(calcPageMainControls.SelectControlForCities["AutomationID"], null, null, "4");
            CustomAssertTwoElementsAreEqual("Bogata (Mures)", selectedOption);

        }

        /// <summary>
        /// Perform all available conversions on the page
        /// </summary>
        public void PerformTheConversionTests()
        {
            GoToTheCalculationsPage();

            List<(string inputBoxId, string fromValue, string convertButtonXPath, string resultId, string toValue)> conversionsToBeUsed = new List<(string inputBoxId, string fromValue, string convertButtonXPath, string resultId, string toValue)> { 
                // Celsius to Farenheit 
                (calcPageMainControls.InputBoxDegreesCelsius["AutomationID"], "1", calcPageMainControls.ButtonConvertToFarenheit["XPathValue"], calcPageMainControls.TextBoxResultOfFarenheitConversion["AutomationID"], "33.8"),
                (calcPageMainControls.InputBoxDegreesCelsius["AutomationID"], "40", calcPageMainControls.ButtonConvertToFarenheit["XPathValue"], calcPageMainControls.TextBoxResultOfFarenheitConversion["AutomationID"], "104"),
                (calcPageMainControls.InputBoxDegreesCelsius["AutomationID"], "0", calcPageMainControls.ButtonConvertToFarenheit["XPathValue"], calcPageMainControls.TextBoxResultOfFarenheitConversion["AutomationID"], "32"),
                (calcPageMainControls.InputBoxDegreesCelsius["AutomationID"], "123", calcPageMainControls.ButtonConvertToFarenheit["XPathValue"], calcPageMainControls.TextBoxResultOfFarenheitConversion["AutomationID"], "253.4"),
                // Farenheit to Celsius
                (calcPageMainControls.InputBoxDegreesFarenheit["AutomationID"], "123", calcPageMainControls.ButtonConvertToCelsius["XPathValue"], calcPageMainControls.TextBoxResultOfCelsiusConversion["AutomationID"], "50.55555555555556"),
                (calcPageMainControls.InputBoxDegreesFarenheit["AutomationID"], "3", calcPageMainControls.ButtonConvertToCelsius["XPathValue"], calcPageMainControls.TextBoxResultOfCelsiusConversion["AutomationID"], "-16.11111111111111"),
                // Kilograms to Pounds
                (calcPageMainControls.InputBoxKilogramsToPounds["AutomationID"], "123", calcPageMainControls.ButtonConvertToPounds["XPathValue"], calcPageMainControls.TextBoxResultOfPoundsConversion["AutomationID"], "271.21500000000003"),
                (calcPageMainControls.InputBoxKilogramsToPounds["AutomationID"], "488.12", calcPageMainControls.ButtonConvertToPounds["XPathValue"], calcPageMainControls.TextBoxResultOfPoundsConversion["AutomationID"], "1076.3046"),
                // Kilograms to Stones
                (calcPageMainControls.InputBoxKilogramsToStones["AutomationID"], "488.12", calcPageMainControls.ButtonConvertToStones["XPathValue"], calcPageMainControls.TextBoxResultOfStonesConversion["AutomationID"], "76.86929133858268"),
                (calcPageMainControls.InputBoxKilogramsToStones["AutomationID"], "253.4", calcPageMainControls.ButtonConvertToStones["XPathValue"], calcPageMainControls.TextBoxResultOfStonesConversion["AutomationID"], "39.90551181102362"),
                // Liters to Gallons
                (calcPageMainControls.InputBoxLitersToGallons["AutomationID"], "123", calcPageMainControls.ButtonConvertToGallons["XPathValue"], calcPageMainControls.TextBoxResultOfGallonsConversion["AutomationID"], "32.49669749009247"),
                (calcPageMainControls.InputBoxLitersToGallons["AutomationID"], "488.12", calcPageMainControls.ButtonConvertToGallons["XPathValue"], calcPageMainControls.TextBoxResultOfGallonsConversion["AutomationID"], "128.96169088507264"),
                // Liters to Pints
                (calcPageMainControls.InputBoxLitersToPints["AutomationID"], "123", calcPageMainControls.ButtonConvertToPints["XPathValue"], calcPageMainControls.TextBoxResultOfPintsConversion["AutomationID"], "259.899"),
                (calcPageMainControls.InputBoxLitersToPints["AutomationID"], "253.4", calcPageMainControls.ButtonConvertToPints["XPathValue"], calcPageMainControls.TextBoxResultOfPintsConversion["AutomationID"], "535.4342"),
                // Meters to Feet
                (calcPageMainControls.InputBoxMetersToFeet["AutomationID"], "123", calcPageMainControls.ButtonConvertToFeet["XPathValue"], calcPageMainControls.TextBoxResultOfFeetConversion["AutomationID"], "403.56300000000005"),
                (calcPageMainControls.InputBoxMetersToFeet["AutomationID"], "253.4", calcPageMainControls.ButtonConvertToFeet["XPathValue"], calcPageMainControls.TextBoxResultOfFeetConversion["AutomationID"], "831.4054000000001"),
                // Meters to Inches
                (calcPageMainControls.InputBoxMetersToInches["AutomationID"], "123", calcPageMainControls.ButtonConvertToInches["XPathValue"], calcPageMainControls.TextBoxResultOfInchesConversion["AutomationID"], "4842.509999999999"),
                (calcPageMainControls.InputBoxMetersToInches["AutomationID"], "253.4", calcPageMainControls.ButtonConvertToInches["XPathValue"], calcPageMainControls.TextBoxResultOfInchesConversion["AutomationID"], "9976.358")
            };

            // For each value in the list perform the conversion
            foreach ((string inputBoxId, string fromValue, string convertButtonXPath, string resultId, string toValue) in conversionsToBeUsed)
            {
                // Perform the conversion and validate the proper result is displayed
                PerformAConversionByType(inputBoxId, fromValue, convertButtonXPath, resultId, toValue);
            }

            // Click the 'Clear all fields' button
            automator.Focus(calcPageMainControls.ButtonClearAllFields["AutomationID"]);
            automator.Click(calcPageMainControls.ButtonClearAllFields["AutomationID"]);

            // Verify that all inputs are properly empty
            foreach ((string inputBoxId, string fromValue, string convertButtonXPath, string resultId, string toValue) in conversionsToBeUsed)
            {
                // Verify that the input box is empty
                CustomAssertTwoElementsAreEqual(string.Empty, automator.GetTextBoxText(inputBoxId));
            }
            
        }
    }
}
