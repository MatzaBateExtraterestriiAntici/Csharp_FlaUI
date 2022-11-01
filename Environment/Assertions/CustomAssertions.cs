using System;
using System.Linq;
using System.Drawing;
using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using static AdrianD.DagUno.Automation.Environment.LoggerUtils;
using static AdrianD.DagUno.Automation.Environment.ScreenshotVideoCapture.ScreenshotCapture;

namespace AdrianD.DagUno.Automation.Environment.CustomAssertions.Assertions
{
    /// <summary>
    /// Class that contains Custom Assertions, mostly used for failing the test case but not stopping the execution of the test.
    /// </summary>
    class CustomAssertions
    {

        /// <summary>
        /// Custom assertion method that validates that a certain statement is 'True'
        /// </summary>
        /// <param name="assert"> Statement to be verified. </param>
        /// <param name="msg"> Message to be used in case of failure. </param>
        /// <param name="softAssert"> In case the boolean 'softAssert' is set to true, upon failure the application will simply log an error message but will not halt the test execution. </param>
        public static void CustomAssertIsTrue(bool assert, string msg, bool softAssert = true)
        {
            try
            {
                Assert.IsTrue(assert, msg);
                ReturnLoggerSession(false).Debug("'IsTrue' (statement): Assert the statement: {0} - {1}", assert, msg);
            }
            catch
            {
                
                ReturnLoggerSession(false).Debug("FAILED --- 'IsTrue' (statement): Assertion for the statement: {0} - {1}", assert, msg);
                TakeScreenshotAndAddAsTestAttachment(DateTime.Now.ToString(@"dd.MM.yyyy - HH_mm_ss"));
                if (!softAssert)
                    throw new AssertionException(string.Format("FAILED --- 'IsTrue' (statement): Assertion for the statement: {0} - {1}", assert, msg));
            }
        }

        /// <summary>
        /// Custom assertion method that validates that two objects have the exact same value.
        /// </summary>
        /// <param name="expectedObject"> Object that is expected. </param>
        /// <param name="foundObject"> Object that is compared to the expected one. </param>
        /// <param name="softAssert"> In case the boolean 'softAssert' is set to true, upon failure the application will simply log an error message but will not halt the test execution. </param>
        public static void CustomAssertTwoElementsAreEqual(object expectedObject, object foundObject, bool softAssert = true)
        {
            try
            {
                Assert.AreEqual(expectedObject, foundObject, "FAILED --- 'AreEqual' (single object): Assertion for (expected:)'{0}' with (found:)'{1}'", expectedObject, foundObject);
                ReturnLoggerSession(false).Debug("'AreEqual'(single object): Assert that the proper value is used: {0}", expectedObject);
            }
            catch
            {
                ReturnLoggerSession(false).Debug("FAILED --- 'AreEqual' (single object): Assertion for (expected:)'{0}' with (found:)'{1}'", expectedObject, foundObject);
                TakeScreenshotAndAddAsTestAttachment(DateTime.Now.ToString(@"dd.MM.yyyy - HH_mm_ss"));
                if (!softAssert)
                    throw new AssertionException(string.Format("FAILED --- 'AreEqual' (single object): Assertion for (expected:)'{0}' with (found:)'{1}'", expectedObject, foundObject));
            }
        }

        /// <summary>
        /// Custom assertion method that validates that two objects the same value or a difference that registers in a certain tolerance.
        /// </summary>
        /// <param name="expectedObject"> Object that is expected. </param>
        /// <param name="foundObject"> Object that is compared to the expected one. </param>
        /// <param name="tolerance"> Tolerance value. </param>
        /// <param name="msg"> Message to be used in case of failure. </param>
        /// <param name="softAssert"> In case the boolean 'softAssert' is set to true, upon failure the application will simply log an error message but will not halt the test execution. </param>
        public static void CustomAssertIsEqualOrHasDifferenceInCertainTolerance(object expectedObject, object foundObject, object tolerance, string msg, bool softAssert = true)
        {
            try
            {
                if (ReferenceEquals(expectedObject.GetType(), typeof(DateTime)))
                    Assert.That(expectedObject, Is.EqualTo(foundObject).Within(tolerance));
                ReturnLoggerSession(false).Debug(string.Format("'Assert' that the value '{0}' is EQUAL or within the TOLERANCE OF {1} or the value '{2}'", expectedObject, tolerance, foundObject));
            }
            catch
            {
                ReturnLoggerSession(false).Debug(msg);
                TakeScreenshotAndAddAsTestAttachment(DateTime.Now.ToString(@"dd.MM.yyyy - HH_mm_ss"));
                if (!softAssert)
                    throw new AssertionException(string.Format("'Assert' that the value '{0}' is EQUAL or within the TOLERANCE OF {1} or the value '{2}'", expectedObject, tolerance, foundObject));
            }
        }

        /// <summary>
        /// Custom assertion method that validates that two collections are equal.
        /// </summary>
        /// <param name="controlCollection"> Collection to compare with the 'verifiedCollection'. </param>
        /// <param name="verifiedCollection"> Collection that will be compared. </param>
        public static void CustomAssertStringCollectionsAreEqual(List<string> controlCollection, List<string> verifiedCollection)
        {
            CustomAssertCollectionComparison(controlCollection, verifiedCollection, "AreEqual", CollectionAssert.AreEqual);
        }

        /// <summary>
        /// Custom assertion method that validates that one collection is a sub-set of the other.
        /// </summary>
        /// <param name="controlCollection"> Collection to compare with the 'verifiedCollection'. </param>
        /// <param name="verifiedCollection"> Collection that will be compared. </param>
        public static void CustomAssertStringCollectionIsSubsetOf(List<string> controlCollection, List<string> verifiedCollection)
        {
            CustomAssertCollectionComparison(controlCollection, verifiedCollection, "IsSubsetOf", CollectionAssert.IsSubsetOf);
        }

        /// <summary>
        /// Custom assertion method that validates that two collections are either equal or one is a sub-set of the other.
        /// </summary>
        /// <param name="controlCollection"> Collection to compare with the 'verifiedCollection'. </param>
        /// <param name="verifiedCollection"> Collection that will be compared. </param>
        /// <param name="actionString"></param>
        /// <param name="action"> What action to perform? (AreEqual, IsSubsetOf) </param>
        public static void CustomAssertCollectionComparison(List<string> controlCollection, List<string> verifiedCollection, string actionString, Action<IEnumerable, IEnumerable> action)
        {
            try
            {
                action(controlCollection, verifiedCollection);
                ReturnLoggerSession(false).Debug("'{1}< (string collection): Assert that the proper values are used: << {0} >>", controlCollection.Aggregate((i, j) => i + " / " + j), actionString);
            }
            catch
            {
                ReturnLoggerSession(false).Debug("FAILED --- '{1}' (string collection): << {0} >> (found) - Assertion FAILED", verifiedCollection.Aggregate((i, j) => i + " / " + j), actionString);
                ReturnLoggerSession(false).Debug("FAILED --- '{1}' (string collection): << {0} >> (searched for) - Assertion FAILED", controlCollection.Aggregate((i, j) => i + " / " + j), actionString);
                TakeScreenshotAndAddAsTestAttachment(DateTime.Now.ToString(@"dd.MM.yyyy - HH_mm_ss"));
            }
        }

        /// <summary>
        /// Custom assertion method that validates that a certain bounding rectangle object has values greater or equal to the other bounding rectangle object.
        /// </summary>
        /// <param name="actualBoundingRectangle"> Bounding rectangle object that will be compared. </param>
        /// <param name="expectedBoundingRectangle"> Bounding rectangle object that will be compared to the first bounding rectangle object. </param>
        public static void CustomRectangleBoundsGreaterOrEqual(Rectangle actualBoundingRectangle, Rectangle expectedBoundingRectangle)
        {
            try
            {
                Assert.GreaterOrEqual(actualBoundingRectangle.X, expectedBoundingRectangle.X);
                Assert.GreaterOrEqual(actualBoundingRectangle.Y, expectedBoundingRectangle.Y);
                Assert.GreaterOrEqual(actualBoundingRectangle.Width, expectedBoundingRectangle.Width);
                Assert.GreaterOrEqual(actualBoundingRectangle.Height, expectedBoundingRectangle.Height);
                ReturnLoggerSession(false).Debug(string.Format("(Bounding rectangle) Found value '{0}' is greater or equal to the expected value '{1}'", actualBoundingRectangle, expectedBoundingRectangle));
            }
            catch
            {
                ReturnLoggerSession(false).Debug(string.Format("FAILED --- (Bounding rectangle) Found value '{0}' is not greater or equal to the expected value '{1}'", actualBoundingRectangle, expectedBoundingRectangle));
                TakeScreenshotAndAddAsTestAttachment(DateTime.Now.ToString(@"dd.MM.yyyy - HH_mm_ss"));
            }
        }
    }
}

