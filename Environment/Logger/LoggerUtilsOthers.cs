using NUnit.Framework;
using static AdrianD.DagUno.Automation.Environment.LoggerUtils;

namespace AdrianD.DagUno.Automation.Environment
{
    public class LoggerUtilsOthers
    {
        public static void StartLogging(string typeOfStart)
        {
            if (typeOfStart == "Application already open")
            {
                ReturnLoggerSession(false).Debug("The Chrome application is now properly opened and ready to be used.");
            }
            else if (typeOfStart == "New launch")
            {
                ReturnLoggerSession(false).Debug("The Chrome application was successfully started.");
            }
            else if (typeOfStart == "Navigation was required")
            {
                ReturnLoggerSession(false).Debug("Navigated to the proper web address in order to start the test.");
            }
        }
        public static void WriteStartTestMessage() { 
            ReturnLoggerSession(false).Debug("STARTING TEST");
            ReturnLoggerSession(false).Debug("---------------------------------------------------------------------------");
        }

        public static void EndOfTest()
        {
            ReturnLoggerSession(false).Debug("---------------------------------------------------------------------------");
            ReturnLoggerSession(false).Debug("ENDING TEST");
            ReturnLoggerSession(false).Debug("RESULT --- The test outcome is: {0}", TestContext.CurrentContext.Result.Outcome.ToString().ToUpper());
            ReturnLoggerSession(true).Debug("");
        }
    }
}