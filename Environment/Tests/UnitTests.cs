using System.Drawing;
using NUnit.Framework;
using System.Collections.Generic;
using static AdrianD.DagUno.Automation.Environment.LoggerUtils;
using static AdrianD.DagUno.Automation.Environment.Fla_UI.OtherUtils;
using static AdrianD.DagUno.Automation.Environment.CustomAssertions.Assertions.CustomAssertions;

namespace AdrianD.DagUno.Automation.Environment.Tests
{
    [TestFixture]
    class UnitTests
    {
        
        private object a = new object();
        private object b = new object();
        private int d = 3;
        private int e = 3;
        private string f = "ABC";
        private string g = "CBA";

        private List<string> l1 = new List<string>() { "123", "456", "789" };
        private List<string> l2 = new List<string>() { "123", "456", "789" };
        private List<string> l3 = new List<string>() { "ABC", "DEF" };
        private List<string> l4 = new List<string>() { };
        private List<string> l5 = new List<string>() { "1", "2", "3", "4", "5", "6", "7"};

        private Rectangle r1 = Rectangle.FromLTRB(100, 100, 200, 200);
        private Rectangle r2 = Rectangle.FromLTRB(100, 100, 200, 200);
        private Rectangle r3 = Rectangle.FromLTRB(500, 500, 1000, 1000);
        private Rectangle r4 = Rectangle.Empty;

        [TestCase("Unit test - CustomAssertions - \"Custom Assert IsTrue\"",
            Author = "AdrianD",
            TestName = "CustomAssertions Class - Verify basic functionality of the \"Custom Assert IsTrue\" method.")]
        [Order(1)]
        [Repeat(1)]
        public void CustomAssertionsClassIsTrue(string testName)
        {
            ReturnLoggerSession(false).Debug(testName);

            // "Custom Assert IsTrue"
            // Verify no exception is thrown while the "Custom Assert IsTrue" method works as intended
            CustomAssertIsTrue(true, "Assertion Failure!!!");
            Assert.DoesNotThrow(() => CustomAssertIsTrue(true, "Assertion Failure!!!", false));
            // Verify no exception is thrown while the "Custom Assert IsTrue" method is failed
            Assert.DoesNotThrow(() => CustomAssertIsTrue(false, "Assertion Failure!!!", true));
            // Verify an exception is thrown while the "Custom Assert IsTrue" method is failed
            Assert.Throws<AssertionException>(() => CustomAssertIsTrue(false, "Assertion Failure!!!", false));

        }

        [TestCase("Unit test - CustomAssertions - \"Custom Assert Are Equal\"",
            Author = "AdrianD",
            TestName = "CustomAssertions Class - Verify basic functionality of the \"Custom Assert Are Equal\" method.")]
        [Order(2)]
        [Repeat(1)]
        public void CustomAssertionsClassAreEqual(string testName)
        {
            ReturnLoggerSession(false).Debug(testName);

            object c = a;

            // "Custom Assert Are Equal"
            // Verify that the "Custom Assert Are Equal" method works as intended when having the same object
            CustomAssertTwoElementsAreEqual(a, c);
            Assert.DoesNotThrow(() => CustomAssertTwoElementsAreEqual(a, c, true));
            Assert.DoesNotThrow(() => CustomAssertTwoElementsAreEqual(d, e, false));
            // Verify no exception is thrown while the "Custom Assert Are Equal" method is failed
            Assert.DoesNotThrow(() => CustomAssertTwoElementsAreEqual(a, b));
            Assert.DoesNotThrow(() => CustomAssertTwoElementsAreEqual(a, d));
            Assert.DoesNotThrow(() => CustomAssertTwoElementsAreEqual(a, e, true));
            Assert.DoesNotThrow(() => CustomAssertTwoElementsAreEqual(f, g, true));
            // Verify an exception is thrown while the "Custom Assert Are Equal" method is failed
            Assert.Throws<AssertionException>(() => CustomAssertTwoElementsAreEqual(a, b, false));
            Assert.Throws<AssertionException>(() => CustomAssertTwoElementsAreEqual(a, d, false));

        }

        [TestCase("Unit test - CustomAssertions - \"Custom Assert Are Equal Or Have Difference In Certain Tollerance\"",
            Author = "AdrianD",
            TestName = "CustomAssertions Class - Verify basic functionality of the \"Custom Assert Are Equal Or Have Difference In Certain Tollerance\" method.")]
        [Order(3)]
        [Repeat(1)]
        public void CustomAssertionsClassAreEqualOrHaveDifferenceInTollerance(string testName)
        {
            ReturnLoggerSession(false).Debug(testName);

            object c = a;

            // "Custom Assert Are Equal Or Have Difference In Certain Tollerance"
            // Verify that the "Custom Assert Are Equal Or Have Difference In Certain Tollerance" method works as intended when having the same object
            Assert.DoesNotThrow(() => CustomAssertIsEqualOrHasDifferenceInCertainTolerance(a, c, null, "Assertion Failure!!!"));
            Assert.DoesNotThrow(() => CustomAssertIsEqualOrHasDifferenceInCertainTolerance(d, e, 0, "Assertion Failure!!!"));
            // Verify no exception is thrown while the "Custom Assert Are Equal Or Have Difference In Certain Tollerance" method is failed
            Assert.DoesNotThrow(() => CustomAssertIsEqualOrHasDifferenceInCertainTolerance(a, b, c, "Assertion Failure!!!"));
            Assert.DoesNotThrow(() => CustomAssertIsEqualOrHasDifferenceInCertainTolerance(a, d, f, "Assertion Failure!!!"));
            Assert.DoesNotThrow(() => CustomAssertIsEqualOrHasDifferenceInCertainTolerance(a, c, g, "Assertion Failure!!!"));

        }

        [TestCase("Unit test - CustomAssertions - \"Custom Assert String Collections Are Equal\" and \"Custom Assert String Collection Is A SubSet Of\"",
            Author = "AdrianD",
            TestName = "CustomAssertions Class - Verify basic functionality of the \"Custom Assert String Collections Are Equal\" and \"Custom Assert String Collection Is A SubSet Of\" methods.")]
        [Order(4)]
        [Repeat(1)]
        public void CustomAssertionsClasStringCollectionsAreEqual(string testName)
        {
            ReturnLoggerSession(false).Debug(testName);

            // "Custom Assert String Collections Are Equal"
            // Verify that the "Custom Assert String Collections Are Equal" method works as intended when having the collection objects
            CustomAssertStringCollectionsAreEqual(l1, l2);
            Assert.DoesNotThrow(() => CustomAssertStringCollectionsAreEqual(l1, l2));
            // Verify no exception is thrown while the "Custom Assert String Collections Are Equal" method is failed
            l2.Reverse();
            Assert.DoesNotThrow(() => CustomAssertStringCollectionsAreEqual(l1, l2));
            Assert.DoesNotThrow(() => CustomAssertStringCollectionsAreEqual(l1, l3));

            // "Custom Assert String Collection Is A SubSet Of"
            // Verify that the "Custom Assert String Collection Is A SubSet Of" method works as intended when having the collection objects
            l2.Reverse();
            l2.RemoveAt(l2.Count - 1);
            CustomAssertStringCollectionIsSubsetOf(l2, l1);
            Assert.DoesNotThrow(() => CustomAssertStringCollectionIsSubsetOf(l2, l1));
            // Verify no exception is thrown while the "Custom Assert String Collection Is A SubSet Of" method is failed
            Assert.DoesNotThrow(() => CustomAssertStringCollectionIsSubsetOf(l1, l3));
            Assert.DoesNotThrow(() => CustomAssertStringCollectionIsSubsetOf(l2, l3));
            Assert.DoesNotThrow(() => CustomAssertStringCollectionIsSubsetOf(l1, l2));

        }

        [TestCase("Unit test - CustomAssertions - \"Custom Assert Rectangle Bounds are Greater or Equal\"",
            Author = "AdrianD",
            TestName = "CustomAssertions Class - Verify basic functionality of the \"Custom Assert Rectangle Bounds are Greater or Equal\" method.")]
        [Order(5)]
        [Repeat(1)]
        public void CustomAssertionsClasRectangleBoundsAreGreaterOrEqual(string testName)
        {
            ReturnLoggerSession(false).Debug(testName);
            
            // "Custom Assert Rectangle Bounds are Greater or Equal"
            // Verify that the "Custom Assert Rectangle Bounds are Greater or Equal" method works as intended when having the collection objects
            CustomRectangleBoundsGreaterOrEqual(r1, r2);
            Assert.DoesNotThrow(() => CustomRectangleBoundsGreaterOrEqual(r1, r2));
            // Verify no exception is thrown while the "Custom Assert Rectangle Bounds are Greater or Equal" method is failed
            Assert.DoesNotThrow(() => CustomRectangleBoundsGreaterOrEqual(r1, r3));
            Assert.DoesNotThrow(() => CustomRectangleBoundsGreaterOrEqual(r4, r2));
            Assert.DoesNotThrow(() => CustomRectangleBoundsGreaterOrEqual(r4, r3));

        }

        [TestCase("Unit test - OtherUtils - \"IckeyShuffle\"",
            Author = "AdrianD",
            TestName = "OtherUtils Class - Verify basic functionality of the \"IckeyShuffle\" method.")]
        [Order(6)]
        [Repeat(1)]
        public void OtherUtilsIckeyShuffle(string testName)
        {
            ReturnLoggerSession(false).Debug(testName);

            // "Ickey Shuffle" 
            // Verify the proper values are returned for the "Ickey Shuffle"
            Assert.DoesNotThrow(() => IckeyShuffle(int.MinValue, int.MaxValue));
            Assert.DoesNotThrow(() => Assert.That(IckeyShuffle(0, 0) == 0));
            Assert.DoesNotThrow(() => Assert.That(1 <= IckeyShuffle(1, 100)));
            Assert.DoesNotThrow(() => Assert.That(IckeyShuffle(1, 100) <= 100));
            // Verify the proper exceptions are returned for the "Ickey Shuffle"
            Assert.Throws<System.ArgumentOutOfRangeException>(() => IckeyShuffle(1, -9));
            Assert.Throws<AssertionException>(() => Assert.That(1 > IckeyShuffle(1, 100)));
            Assert.Throws<AssertionException>(() => Assert.That(IckeyShuffle(1, 100) > 100));
            Assert.Throws<AssertionException>(() => Assert.That(IckeyShuffle(int.MinValue, int.MaxValue).GetType() == typeof(double)));
            Assert.Throws<System.FormatException>(() => IckeyShuffle(int.Parse("a"), 10));
        }

        [TestCase("Unit test - OtherUtils - \"RandomUnsortedSublist\"",
            Author = "AdrianD",
            TestName = "OtherUtils Class - Verify basic functionality of the \"RandomUnsortedSublist\" method.")]
        [Order(7)]
        [Repeat(1)]
        public void OtherUtilsRandomUnsortedSublist(string testName)
        {
            ReturnLoggerSession(false).Debug(testName);

            // "Return Unsorted Sublist" 
            // Verify the proper values are returned for the "Return Unsorted Sublist"
            Assert.DoesNotThrow(() => RandomUnsortedSublist(l1, 1));
            Assert.DoesNotThrow(() => RandomUnsortedSublist(l1, l1.Count));
            Assert.DoesNotThrow(() => Assert.That(RandomUnsortedSublist(l1, 0).Count == 0));
            Assert.DoesNotThrow(() => Assert.That(RandomUnsortedSublist(l2, 1).Count == 1));
            Assert.DoesNotThrow(() => Assert.That(RandomUnsortedSublist(l2, 1).GetType() == typeof(List<string>)));
            // Verify the proper exceptions are returned for the "Return Unsorted Sublist"
            Assert.Throws<System.ArgumentOutOfRangeException>(() => RandomUnsortedSublist(l4, 2));
            Assert.Throws<System.FormatException>(() => RandomUnsortedSublist(l1, int.Parse("a")));
            Assert.Throws<System.NullReferenceException>(() => RandomUnsortedSublist(null, int.MaxValue));
            Assert.Throws<AssertionException>(() => Assert.That(RandomUnsortedSublist(l3, 2).GetType() == typeof(double)));
        }
    }
}
