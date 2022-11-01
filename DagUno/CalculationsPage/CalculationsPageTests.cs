using NUnit.Framework;
using AdrianD.DagUno.Automation.Environment;
using static AdrianD.DagUno.Automation.Environment.LoggerUtils;
using static AdrianD.DagUno.Automation.Environment.LoggerUtilsOthers;
using static AdrianD.DagUno.Automation.Environment.Fla_UI.OtherUtils;
using static AdrianD.DagUno.Automation.Environment.StartChromeApplication;
using static AdrianD.DagUno.Automation.Environment.ScreenshotVideoCapture.VideoCapture;

namespace AdrianD.DagUno.Automation.DagUno.CalculationsPage
{
    public class CalculationsPageTests
    {

        [OneTimeSetUp]
        public void PrepareEnvironment()
        {
            ChromeManualStart(false);
        }

        protected static IUIAutomatorWrapper UIAutomator = UIAutomatorFactory.Automator;


        [SetUp]
        public void GetSession()
        {
            videoReturn = Start();
            UIAutomator.StartSession();
        }

        [TestCase("Calculations Page - Basic conversions",
            Author = "AdrianD",
            TestName = "1 - Calculations Area - Verify basic conversions")]
        [Order(1)]
        [Repeat(1)]
        [Category("SmokeTest")]
        [Category("CalculationsPageTests")]
        [Category("General")]
        [Category("VerifyContents")]
        public void GoToTheCalculationsPageAndVerifyAllElementsAndDefaultValues(string testName)
        {
            ReturnLoggerSession(false).Debug(testName);

            var calculationsPage = new CalculationsPageMethods(UIAutomator);
            calculationsPage.PerformTheConversionTests();

        }

        [TestCase("Calculations Page - Select cities",
            Author = "AdrianD",
            TestName = "2 - Calculations Area - Verify select cities control")]
        [Order(1)]
        [Repeat(1)]
        [Category("SmokeTest")]
        [Category("CalculationsPageTests")]
        [Category("General")]
        [Category("VerifyContents")]
        public void GoToTheCalculationsPageAndVerifySelectCitiesControls(string testName)
        {
            ReturnLoggerSession(false).Debug(testName);

            var calculationsPage = new CalculationsPageMethods(UIAutomator);
            calculationsPage.SelectControlCitiesTests();

        }

        [TearDown]
        public void EndTestsFeatures()
        {
            EndOfTest();
            PerformCleanUpActivitiesOnTheMachine();
            Stop(videoReturn.Process, videoReturn.Name);
        }
    }
}
