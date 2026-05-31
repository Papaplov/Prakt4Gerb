using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using Prakt4;

namespace Prakt4.Tests
{
    [TestClass]
    public class CalculationsTests
    {
        private readonly Calculations _calc = new Calculations();

        [TestMethod]
        public void Test_ExampleFromTask()
        {
            var start = new TimeSpan[]
            {
                TimeSpan.FromHours(10), TimeSpan.FromHours(11), TimeSpan.FromHours(15),
                TimeSpan.FromHours(15).Add(TimeSpan.FromMinutes(30)),
                TimeSpan.FromHours(16).Add(TimeSpan.FromMinutes(50))
            };
            int[] durations = { 60, 30, 10, 10, 40 };
            var begin = TimeSpan.FromHours(8);
            var end = TimeSpan.FromHours(18);
            int consult = 30;

            string[] expected =
            {
                "08:00-08:30", "08:30-09:00", "09:00-09:30", "09:30-10:00",
                "11:30-12:00", "12:00-12:30", "12:30-13:00", "13:00-13:30",
                "13:30-14:00", "14:00-14:30", "14:30-15:00", "15:40-16:10",
                "16:10-16:40", "17:30-18:00"
            };

            var actual = _calc.AvailablePeriods(start, durations, begin, end, consult);
            CollectionAssert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void Test_EmptySchedule()
        {
            var actual = _calc.AvailablePeriods(new TimeSpan[0], new int[0],
                TimeSpan.FromHours(9), TimeSpan.FromHours(17), 30);
            Assert.AreEqual(16, actual.Length);
            Assert.AreEqual("09:00-09:30", actual[0]);
            Assert.AreEqual("16:30-17:00", actual[15]);
        }

        [TestMethod]
        public void Test_SingleBusyInMiddle()
        {
            var actual = _calc.AvailablePeriods(new[] { TimeSpan.FromHours(12) }, new[] { 60 },
                TimeSpan.FromHours(9), TimeSpan.FromHours(18), 30);
            Assert.AreEqual(16, actual.Length);
            Assert.AreEqual("11:30-12:00", actual[5]);
            Assert.AreEqual("13:00-13:30", actual[6]);
        }

        [TestMethod]
        public void Test_ConsultationLongerThanAnyFreeSlot()
        {
            var actual = _calc.AvailablePeriods(
                new[] { TimeSpan.FromHours(10), TimeSpan.FromHours(14) }, new[] { 60, 60 },
                TimeSpan.FromHours(9), TimeSpan.FromHours(18), 181);
            Assert.AreEqual(0, actual.Length);
        }

        [TestMethod]
        public void Test_BusyOutsideWorkingHours()
        {
            var actual = _calc.AvailablePeriods(new[] { TimeSpan.FromHours(7), TimeSpan.FromHours(19) }, new[] { 120, 60 },
                TimeSpan.FromHours(9), TimeSpan.FromHours(18), 60);
            Assert.AreEqual(9, actual.Length);
            Assert.AreEqual("09:00-10:00", actual[0]);
            Assert.AreEqual("17:00-18:00", actual[8]);
        }

        [TestMethod]
        public void Test_OverlappingBusyIntervals()
        {
            var start = new[]
            {
                TimeSpan.FromHours(10),
                TimeSpan.FromHours(10).Add(TimeSpan.FromMinutes(30)),
                TimeSpan.FromHours(11)
            };
            var actual = _calc.AvailablePeriods(start, new[] { 60, 60, 30 },
                TimeSpan.FromHours(9), TimeSpan.FromHours(12), 30);
            string[] expected = { "09:00-09:30", "09:30-10:00", "11:30-12:00" };
            CollectionAssert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void Test_BusyEdgesMatchWorkingHours()
        {
            var actual = _calc.AvailablePeriods(new[] { TimeSpan.FromHours(9), TimeSpan.FromHours(17) }, new[] { 60, 60 },
                TimeSpan.FromHours(9), TimeSpan.FromHours(18), 30);
            Assert.AreEqual(14, actual.Length);
            Assert.AreEqual("10:00-10:30", actual[0]);
            Assert.AreEqual("16:30-17:00", actual[13]);
        }

        [TestMethod]
        public void Test_DifferentConsultationTime()
        {
            var actual = _calc.AvailablePeriods(new[] { TimeSpan.FromHours(10), TimeSpan.FromHours(12) }, new[] { 30, 30 },
                TimeSpan.FromHours(9), TimeSpan.FromHours(13), 45);
            string[] expected = { "09:00-09:45", "10:30-11:15", "11:15-12:00" };
            CollectionAssert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void Test_FullDayBusy()
        {
            var actual = _calc.AvailablePeriods(new[] { TimeSpan.FromHours(8) }, new[] { 600 },
                TimeSpan.FromHours(8), TimeSpan.FromHours(18), 30);
            Assert.AreEqual(0, actual.Length);
        }

        [TestMethod]
        public void Test_ConsultationTimeZero_ReturnsEmpty()
        {
            var actual = _calc.AvailablePeriods(new TimeSpan[0], new int[0],
                TimeSpan.FromHours(9), TimeSpan.FromHours(17), 0);
            Assert.AreEqual(0, actual.Length);
        }
    }
}