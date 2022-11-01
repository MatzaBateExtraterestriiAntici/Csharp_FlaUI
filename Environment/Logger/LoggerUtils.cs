using NLog;
using NLog.Config;
using NLog.Targets;
using NUnit.Framework;
using System;
using System.IO;
using System.Reflection;

namespace AdrianD.DagUno.Automation.Environment
{
    public static class LoggerUtils
    {
        public static Logger ReturnLoggerSession(bool isHeader)
        {
            LoggingConfiguration config = new LoggingConfiguration(); // Create configuration object

            FileTarget fileTarget = new FileTarget();
            config.AddTarget("file", fileTarget);
            ConsoleTarget consoleTarget = new ConsoleTarget();
            config.AddTarget("console", consoleTarget);


            //Set target properties
            string filePath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + @"/TestResults/";   // Relative file path - pointing to the executing location
            string fileName = @"TestResult - ${date:format=dd-MM-yyyy}.txt";    // Name of file

            fileTarget.CreateDirs = true;   // Create directory if not already existing
            fileTarget.FileName = filePath + fileName;  // File name
            fileTarget.Header = TestContext.CurrentContext.Test.FullName;   // Full name of the test 

            string layout = "";
            string textBody = String.Format("{0} --- {1} --- {2}", TestContext.CurrentContext.Test.ID, "${date:format=dd\\/MM\\/yyyy \\- HH\\:mm\\:ss}", "'${message}'"); // format message
            if (isHeader)
            {
                layout = "\n";
                fileTarget.Footer = null;
            }
            else
                layout = textBody;

            fileTarget.Layout = layout;
            consoleTarget.Layout = layout;

            //Define rules
            LoggingRule rule1 = new LoggingRule("*", LogLevel.Debug, fileTarget);
            config.LoggingRules.Add(rule1);
            LoggingRule rule2 = new LoggingRule("*", LogLevel.Debug, consoleTarget);
            config.LoggingRules.Add(rule2);

            //Activate the configuration
            LogManager.Configuration = config;

            return LogManager.GetLogger("LoggerUtils");
        }
    }

    public static class PerformanceLogger
    {
        public static Logger ReturnPerformanceLoggerSession(bool isHeader = false, bool isTime = true)
        {
            LoggingConfiguration config = new LoggingConfiguration(); // Create configuration object

            FileTarget fileTarget = new FileTarget();
            config.AddTarget("file", fileTarget);
            ConsoleTarget consoleTarget = new ConsoleTarget();
            config.AddTarget("console", consoleTarget);

            //Set target properties
            string filePath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + @"/TestResults/";   // Relative file path - pointing to the executing location
            string fileName = @"TestResult - Performance - ${date:format=dd-MM-yyyy}.txt";    // Name of file

            fileTarget.CreateDirs = true;   // Create directory if not already existing
            fileTarget.FileName = filePath + fileName;  // File name
            fileTarget.Header = TestContext.CurrentContext.Test.FullName;   // Full name of the test 

            string msgToBeUsed = "";
            if (isTime)
            {
                msgToBeUsed = "${date:format=dd\\/MM\\/yyyy \\- HH\\:mm\\:ss} --- ${message}"; // format message
            }
            else
                msgToBeUsed = "'${message}'";
            string textBody = String.Format("{0} --- {1} --- {2}", TestContext.CurrentContext.Test.ID, "${date:format=dd\\/MM\\/yyyy \\- HH\\:mm\\:ss}", msgToBeUsed); // format message
            fileTarget.Layout = textBody;
            consoleTarget.Layout = textBody;

            if (isHeader)
                fileTarget.Layout = "";

            //Define rules
            LoggingRule rule1 = new LoggingRule("*", LogLevel.Debug, fileTarget);
            config.LoggingRules.Add(rule1);
            LoggingRule rule2 = new LoggingRule("*", LogLevel.Debug, consoleTarget);
            config.LoggingRules.Add(rule2);

            //Activate the configuration
            LogManager.Configuration = config;

            return LogManager.GetLogger("PerformanceLogger");
        }
    }

    public static class PerformanceLoggerBrief
    {
        public static Logger ReturnPerformanceLoggerSessionBrief()
        {
            LoggingConfiguration config = new LoggingConfiguration(); // Create configuration object

            FileTarget fileTarget = new FileTarget();
            config.AddTarget("file", fileTarget);

            //Set target properties
            string filePath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + @"/TestResults/";   // Relative file path - pointing to the executing location
            string fileName = @"TestResult - Performance Brief - ${date:format=dd-MM-yyyy}.txt";    // Name of file

            fileTarget.CreateDirs = true;   // Create directory if not already existing
            fileTarget.FileName = filePath + fileName;  // File name
            fileTarget.Header = TestContext.CurrentContext.Test.FullName;   // Full name of the test 
            fileTarget.Layout = "${message}"; // format message

            //Define rules
            LoggingRule rule1 = new LoggingRule("*", LogLevel.Debug, fileTarget);
            config.LoggingRules.Add(rule1);

            //Activate the configuration
            LogManager.Configuration = config;

            return LogManager.GetLogger("PerformanceLoggerBrief");
        }
    }
}