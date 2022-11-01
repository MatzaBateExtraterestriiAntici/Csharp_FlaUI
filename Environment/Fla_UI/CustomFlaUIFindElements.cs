using NLog;
using System.Collections.Generic;
using FlaUI.Core.AutomationElements;
using static AdrianD.DagUno.Automation.Environment.LoggerUtils;

namespace AdrianD.DagUno.Automation.Environment.Fla_UI
{
    /// <summary>
    /// Class that contains Custom Fla UI find elements methods.
    /// </summary>
    class CustomFlaUIFindElements
    {
        private static Logger log;

        public CustomFlaUIFindElements()
        {
            log = ReturnLoggerSession(false);
        }

        /// <summary>
        /// Helper function to find and return the needed element.
        /// </summary>
        /// <param name="FlaUIW"> Window used to search for the element. </param>
        /// <param name="automationId"> ID value of the element. </param>
        /// <param name="xPath"> (Optional) Xpath value of the element. (default = null) </param>
        /// <returns> Returns the element that was searched for. </returns>
        public static AutomationElement ReturnFoundElement(Window FlaUIW, string automationId, string xPath = null)
        {
            AutomationElement found = null;
            if (automationId != null)
                found = FlaUIW.FindFirstDescendant(cf => cf.ByAutomationId(automationId));
            if (found == null && xPath != null)
            {
                found = FlaUIW.FindFirstByXPath(xPath);
                if (found == null)
                    found = FlaUIW.FindAllChildren(cf => cf.ByClassName(automationId))[0];
            }

            ReturnLoggerSession(false).Debug(string.Format("Found the element {0}", found.ToString()));
            return found;
        }

        /// <summary>
        /// Helper function to find and return a certain Automation Element by searching for a parent element (parentAutomationId) then returning the proper child (childXPath)
        /// </summary>
        /// <param name="FlaUIW"> Window used to search for the element. </param>
        /// <param name="parentAutomationId"> ID value of the parent element. </param>
        /// <param name="childXPath"> Xpath value of the child element.</param>
        /// <returns> Returns the element that was searched for. </returns>
        public static AutomationElement ReturnFoundElementByParentIdThenChildXpath(Window FlaUIW, string parentAutomationId, string childXPath)
        {
            return FlaUIW.FindFirstDescendant(cf => cf.ByAutomationId(parentAutomationId)).FindFirstByXPath(childXPath);
        }

        /// <summary>
        /// Helper function to find and return a list with all elements that match a certain criteria.
        /// </summary>
        /// <param name="FlaUIW"> Window used to search for the elements. </param>
        /// <param name="automationId"> ID value of the elements. </param>
        /// <param name="xPath"> (Optional) Xpath value of the elements. (default = null) </param>
        /// <returns> Returns the elements that was searched for as a List of AutomationElements. </returns>
        public static List<AutomationElement> ReturnAllFoundElements(Window FlaUIW, string automationId, string xPath = null)
        {
            AutomationElement[] found = null;
            if (automationId != null)
                found = FlaUIW.FindAllDescendants(cf => cf.ByAutomationId(automationId));
            if (found == null && xPath != null)
                found = FlaUIW.FindAllByXPath(xPath);
            return new List<AutomationElement>(found);
        }
    }
}
