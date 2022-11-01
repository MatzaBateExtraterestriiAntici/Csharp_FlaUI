using System.Collections.Generic;

namespace AdrianD.DagUno.Automation.DagUno.CalculationsPage
{
    class CalculationsPageRepository
    {
        public class MainControls
        {
            /// <summary>
            /// Return values related to the 'INPUT BOX - Degees Celsius' element on the Calculations Page.
            /// Available return values:  AutomationID, Name, Value, XPathValue, LocalizedControlType
            /// </summary>
            public Dictionary<string, string> InputBoxDegreesCelsius
            {
                get {
                    return new Dictionary<string, string>(){
                        { "AutomationID", "celsiusInputBox"},
                        { "Name", "Add value.."},
                        { "Value", ""},
                        { "XPathValue", "//*[@id='celsiusInputBox']"},
                        { "LocalizedControlType", "edit" }
                    };
                }
            }

            /// <summary>
            /// Return values related to the 'Button - Convert to Farenheit' element on the Calculations Page.
            /// Available return values:  AutomationID, Name, Value, XPathValue 
            /// </summary>
            public Dictionary<string, string> ButtonConvertToFarenheit
            {
                get
                {
                    return new Dictionary<string, string>(){
                        { "AutomationID", "celsiusInputBox"},
                        { "Name", "Convert to Fahrenheit"},
                        { "Value", ""},
                        { "XPathValue", "//*[@Name='Convert to Fahrenheit']"},
                        { "LocalizedControlType", "button" }
                    };
                }
            }

            /// <summary>
            /// Return values related to the 'Text Box - Convert to Farenheit' element on the Calculations Page.
            /// Available return values:  AutomationID, Name, Value, XPathValue 
            /// </summary>
            public Dictionary<string, string> TextBoxResultOfFarenheitConversion
            {
                get
                {
                    return new Dictionary<string, string>(){
                        { "AutomationID", "celsiusToFarenheitResult"},
                        { "Name", ""},
                        { "Value", ""},
                        { "XPathValue", "//*[@id='celsiusToFarenheitResult']"},
                        { "LocalizedControlType", "status bar" }
                    };
                }
            }

            /// <summary>
            /// Return values related to the 'INPUT BOX - Degees Celsius' element on the Calculations Page.
            /// Available return values:  AutomationID, Name, Value, XPathValue, LocalizedControlType
            /// </summary>
            public Dictionary<string, string> InputBoxDegreesFarenheit
            {
                get
                {
                    return new Dictionary<string, string>(){
                        { "AutomationID", "fahrenheitInputBox"},
                        { "Name", "Add value.."},
                        { "Value", ""},
                        { "XPathValue", "//*[@id='fahrenheitInputBox']"},
                        { "LocalizedControlType", "edit" }
                    };
                }
            }

            /// <summary>
            /// Return values related to the 'Button - Convert to Celsius' element on the Calculations Page.
            /// Available return values:  AutomationID, Name, Value, XPathValue 
            /// </summary>
            public Dictionary<string, string> ButtonConvertToCelsius
            {
                get
                {
                    return new Dictionary<string, string>(){
                        { "AutomationID", "celsiusInputBox"},
                        { "Name", "Convert to Celsius"},
                        { "Value", ""},
                        { "XPathValue", "//*[@Name='Convert to Celsius']"},
                        { "LocalizedControlType", "button" }
                    };
                }
            }

            /// <summary>
            /// Return values related to the 'Text Box - Convert to Celsius' element on the Calculations Page.
            /// Available return values:  AutomationID, Name, Value, XPathValue 
            /// </summary>
            public Dictionary<string, string> TextBoxResultOfCelsiusConversion
            {
                get
                {
                    return new Dictionary<string, string>(){
                        { "AutomationID", "farenheitToCelsiusResult"},
                        { "Name", ""},
                        { "Value", ""},
                        { "XPathValue", "//*[@id='farenheitToCelsiusResult']"},
                        { "LocalizedControlType", "status bar" }
                    };
                }
            }

            /// <summary>
            /// Return values related to the 'INPUT BOX - Kilograms to Pounds' element on the Calculations Page.
            /// Available return values:  AutomationID, Name, Value, XPathValue, LocalizedControlType
            /// </summary>
            public Dictionary<string, string> InputBoxKilogramsToPounds
            {
                get
                {
                    return new Dictionary<string, string>(){
                        { "AutomationID", "kilogramsToPoundsInputBox"},
                        { "Name", "Add value.."},
                        { "Value", ""},
                        { "XPathValue", "//*[@id='kilogramsToPoundsInputBox']"},
                        { "LocalizedControlType", "edit" }
                    };
                }
            }

            /// <summary>
            /// Return values related to the 'Button - Convert to Pounds' element on the Calculations Page.
            /// Available return values:  AutomationID, Name, Value, XPathValue 
            /// </summary>
            public Dictionary<string, string> ButtonConvertToPounds
            {
                get
                {
                    return new Dictionary<string, string>(){
                        { "AutomationID", ""},
                        { "Name", "Convert to Pounds"},
                        { "Value", ""},
                        { "XPathValue", "//*[@Name='Convert to Pounds']"},
                        { "LocalizedControlType", "button" }
                    };
                }
            }

            /// <summary>
            /// Return values related to the 'Text Box - Convert to Pounds' element on the Calculations Page.
            /// Available return values:  AutomationID, Name, Value, XPathValue 
            /// </summary>
            public Dictionary<string, string> TextBoxResultOfPoundsConversion
            {
                get
                {
                    return new Dictionary<string, string>(){
                        { "AutomationID", "kilogramsToPoundsResult"},
                        { "Name", ""},
                        { "Value", ""},
                        { "XPathValue", "//*[@id='kilogramsToPoundsResult']"},
                        { "LocalizedControlType", "status bar" }
                    };
                }
            }

            /// <summary>
            /// Return values related to the 'INPUT BOX - Kilograms to Stones' element on the Calculations Page.
            /// Available return values:  AutomationID, Name, Value, XPathValue, LocalizedControlType
            /// </summary>
            public Dictionary<string, string> InputBoxKilogramsToStones
            {
                get
                {
                    return new Dictionary<string, string>(){
                        { "AutomationID", "kilogramsToStonesInputBox"},
                        { "Name", "Add value.."},
                        { "Value", ""},
                        { "XPathValue", "//*[@id='kilogramsToStonesInputBox']"},
                        { "LocalizedControlType", "edit" }
                    };
                }
            }

            /// <summary>
            /// Return values related to the 'Button - Convert to Stones' element on the Calculations Page.
            /// Available return values:  AutomationID, Name, Value, XPathValue 
            /// </summary>
            public Dictionary<string, string> ButtonConvertToStones
            {
                get
                {
                    return new Dictionary<string, string>(){
                        { "AutomationID", ""},
                        { "Name", "Convert to Stones"},
                        { "Value", ""},
                        { "XPathValue", "//*[@Name='Convert to Stones']"},
                        { "LocalizedControlType", "button" }
                    };
                }
            }

            /// <summary>
            /// Return values related to the 'Text Box - Convert to Stones' element on the Calculations Page.
            /// Available return values:  AutomationID, Name, Value, XPathValue 
            /// </summary>
            public Dictionary<string, string> TextBoxResultOfStonesConversion
            {
                get
                {
                    return new Dictionary<string, string>(){
                        { "AutomationID", "kilogramsToStonesResult"},
                        { "Name", ""},
                        { "Value", ""},
                        { "XPathValue", "//*[@id='kilogramsToStonesResult']"},
                        { "LocalizedControlType", "status bar" }
                    };
                }
            }

            /// <summary>
            /// Return values related to the 'INPUT BOX - Liters to Gallons' element on the Calculations Page.
            /// Available return values:  AutomationID, Name, Value, XPathValue, LocalizedControlType
            /// </summary>
            public Dictionary<string, string> InputBoxLitersToGallons
            {
                get
                {
                    return new Dictionary<string, string>(){
                        { "AutomationID", "litresToGallonsInputBox"},
                        { "Name", "Add value.."},
                        { "Value", ""},
                        { "XPathValue", "//*[@id='litresToGallonsInputBox']"},
                        { "LocalizedControlType", "edit" }
                    };
                }
            }

            /// <summary>
            /// Return values related to the 'Button - Convert to Gallons' element on the Calculations Page.
            /// Available return values:  AutomationID, Name, Value, XPathValue 
            /// </summary>
            public Dictionary<string, string> ButtonConvertToGallons
            {
                get
                {
                    return new Dictionary<string, string>(){
                        { "AutomationID", ""},
                        { "Name", "Convert to Gallons"},
                        { "Value", ""},
                        { "XPathValue", "//*[@Name='Convert to Gallons']"},
                        { "LocalizedControlType", "button" }
                    };
                }
            }

            /// <summary>
            /// Return values related to the 'Text Box - Convert to Gallons' element on the Calculations Page.
            /// Available return values:  AutomationID, Name, Value, XPathValue 
            /// </summary>
            public Dictionary<string, string> TextBoxResultOfGallonsConversion
            {
                get
                {
                    return new Dictionary<string, string>(){
                        { "AutomationID", "litresToGallonsResult"},
                        { "Name", ""},
                        { "Value", ""},
                        { "XPathValue", "//*[@id='litresToGallonsResult']"},
                        { "LocalizedControlType", "status bar" }
                    };
                }
            }

            /// <summary>
            /// Return values related to the 'INPUT BOX - Liters to Pints' element on the Calculations Page.
            /// Available return values:  AutomationID, Name, Value, XPathValue, LocalizedControlType
            /// </summary>
            public Dictionary<string, string> InputBoxLitersToPints
            {
                get
                {
                    return new Dictionary<string, string>(){
                        { "AutomationID", "litresToPintsInputBox"},
                        { "Name", "Add value.."},
                        { "Value", ""},
                        { "XPathValue", "//*[@id='litresToPintsInputBox']"},
                        { "LocalizedControlType", "edit" }
                    };
                }
            }

            /// <summary>
            /// Return values related to the 'Button - Convert to Pints' element on the Calculations Page.
            /// Available return values:  AutomationID, Name, Value, XPathValue 
            /// </summary>
            public Dictionary<string, string> ButtonConvertToPints
            {
                get
                {
                    return new Dictionary<string, string>(){
                        { "AutomationID", ""},
                        { "Name", "Convert to Pints"},
                        { "Value", ""},
                        { "XPathValue", "//*[@Name='Convert to Pints']"},
                        { "LocalizedControlType", "button" }
                    };
                }
            }

            /// <summary>
            /// Return values related to the 'Text Box - Convert to Pints' element on the Calculations Page.
            /// Available return values:  AutomationID, Name, Value, XPathValue 
            /// </summary>
            public Dictionary<string, string> TextBoxResultOfPintsConversion
            {
                get
                {
                    return new Dictionary<string, string>(){
                        { "AutomationID", "litresToPintsResult"},
                        { "Name", ""},
                        { "Value", ""},
                        { "XPathValue", "//*[@id='litresToPintsResult']"},
                        { "LocalizedControlType", "status bar" }
                    };
                }
            }

            /// <summary>
            /// Return values related to the 'INPUT BOX - Meters to Feet' element on the Calculations Page.
            /// Available return values:  AutomationID, Name, Value, XPathValue, LocalizedControlType
            /// </summary>
            public Dictionary<string, string> InputBoxMetersToFeet
            {
                get
                {
                    return new Dictionary<string, string>(){
                        { "AutomationID", "metersToFeetInputBox"},
                        { "Name", "Add value.."},
                        { "Value", ""},
                        { "XPathValue", "//*[@id='metersToFeetInputBox']"},
                        { "LocalizedControlType", "edit" }
                    };
                }
            }

            /// <summary>
            /// Return values related to the 'Button - Convert to Feet' element on the Calculations Page.
            /// Available return values:  AutomationID, Name, Value, XPathValue 
            /// </summary>
            public Dictionary<string, string> ButtonConvertToFeet
            {
                get
                {
                    return new Dictionary<string, string>(){
                        { "AutomationID", ""},
                        { "Name", "Convert to Feet"},
                        { "Value", ""},
                        { "XPathValue", "//*[@Name='Convert to Feet']"},
                        { "LocalizedControlType", "button" }
                    };
                }
            }

            /// <summary>
            /// Return values related to the 'Text Box - Convert to Feet' element on the Calculations Page.
            /// Available return values:  AutomationID, Name, Value, XPathValue 
            /// </summary>
            public Dictionary<string, string> TextBoxResultOfFeetConversion
            {
                get
                {
                    return new Dictionary<string, string>(){
                        { "AutomationID", "metersToFeetResult"},
                        { "Name", ""},
                        { "Value", ""},
                        { "XPathValue", "//*[@id='metersToFeetResult']"},
                        { "LocalizedControlType", "status bar" }
                    };
                }
            }

            /// <summary>
            /// Return values related to the 'INPUT BOX - Meters to Inches' element on the Calculations Page.
            /// Available return values:  AutomationID, Name, Value, XPathValue, LocalizedControlType
            /// </summary>
            public Dictionary<string, string> InputBoxMetersToInches
            {
                get
                {
                    return new Dictionary<string, string>(){
                        { "AutomationID", "metersToInchesInputBox"},
                        { "Name", "Add value.."},
                        { "Value", ""},
                        { "XPathValue", "//*[@id='metersToInchesInputBox']"},
                        { "LocalizedControlType", "edit" }
                    };
                }
            }

            /// <summary>
            /// Return values related to the 'Button - Convert to Inches' element on the Calculations Page.
            /// Available return values:  AutomationID, Name, Value, XPathValue 
            /// </summary>
            public Dictionary<string, string> ButtonConvertToInches
            {
                get
                {
                    return new Dictionary<string, string>(){
                        { "AutomationID", ""},
                        { "Name", "Convert to Inches"},
                        { "Value", ""},
                        { "XPathValue", "//*[@Name='Convert to Inches']"},
                        { "LocalizedControlType", "button" }
                    };
                }
            }

            /// <summary>
            /// Return values related to the 'Text Box - Convert to Inches' element on the Calculations Page.
            /// Available return values:  AutomationID, Name, Value, XPathValue 
            /// </summary>
            public Dictionary<string, string> TextBoxResultOfInchesConversion
            {
                get
                {
                    return new Dictionary<string, string>(){
                        { "AutomationID", "metersToInchesResult"},
                        { "Name", ""},
                        { "Value", ""},
                        { "XPathValue", "//*[@id='metersToInchesResult']"},
                        { "LocalizedControlType", "status bar" }
                    };
                }
            }

            /// <summary>
            /// Return values related to the 'Select control - Cities' element on the Calculations Page.
            /// Available return values:  AutomationID, Name, Value, XPathValue 
            /// </summary>
            public Dictionary<string, string> SelectControlForCities
            {
                get
                {
                    return new Dictionary<string, string>(){
                        { "AutomationID", "listOfCitiesSelectControl"},
                        { "Name", ""},
                        { "Value", ""},
                        { "XPathValue", "//*[@id='listOfCitiesSelectControl']"},
                        { "LocalizedControlType", "list" }
                    };
                }
            }

            /// <summary>
            /// Return values related to the 'Checkbox - Cities - Is it summertime?' element on the Calculations Page.
            /// Available return values:  AutomationID, Name, Value, XPathValue 
            /// </summary>
            public Dictionary<string, string> CheckboxForCitiesSummertime
            {
                get
                {
                    return new Dictionary<string, string>(){
                        { "AutomationID", "checkBoxDaylightSavings"},
                        { "Name", ""},
                        { "Value", ""},
                        { "XPathValue", "//*[@id='checkBoxDaylightSavings']"},
                        { "LocalizedControlType", "checkbox" }
                    };
                }
            }

            /// <summary>
            /// Return values related to the 'Text Container - Cities - Result text' element on the Calculations Page.
            /// Available return values:  AutomationID, Name, Value, XPathValue 
            /// </summary>
            public Dictionary<string, string> TextContainerForCitiesResult
            {
                get
                {
                    return new Dictionary<string, string>(){
                        { "AutomationID", "timeInDifferentCities"},
                        { "Name", ""},
                        { "Value", ""},
                        { "XPathValue", "//*[@id='timeInDifferentCities']"},
                        { "LocalizedControlType", "group" }
                    };
                }
            }

            /// <summary>
            /// Return values related to the 'Button - Clear all fields' element on the Calculations Page.
            /// Available return values:  AutomationID, Name, Value, XPathValue 
            /// </summary>
            public Dictionary<string, string> ButtonClearAllFields
            {
                get
                {
                    return new Dictionary<string, string>(){
                        { "AutomationID", "buttonClearAllFieldsOnCalculationsPage"},
                        { "Name", ""},
                        { "Value", ""},
                        { "XPathValue", "//*[@id='buttonClearAllFieldsOnCalculationsPage']"},
                        { "LocalizedControlType", "button" }
                    };
                }
            }
        }
    }
}
