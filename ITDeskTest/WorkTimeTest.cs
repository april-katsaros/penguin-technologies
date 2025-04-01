using ITDesk;

namespace ITDeskTest;
/// <summary>
/// Author: April Katsaros
/// This class holds all necessary tests for the WorkTime class
/// </summary>
[TestClass]
public class WorkTimeTest {
    /// <summary>
    /// Tests WorkTime's ToString
    /// </summary>
    [TestMethod]
    public void TestToString() {
        WorkTime w = new WorkTime(new DateTime(2025, 1, 1), new DateTime(2025, 1, 2));

        string expected = "2025-01-01 12:00:00 AM - 2025-01-02 12:00:00 AM";
        string actual = w.ToString();

        Assert.AreEqual(expected, actual);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentOutOfRangeException),
    "Start time cannot be during or after end time!")]
    public void TestSetStartTime_AfterEndTime() {
        WorkTime w = new WorkTime(new DateTime(2025, 04, 12), new DateTime(2025, 03, 12));
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentOutOfRangeException),
    "End time cannot be during or after end time!")]
    public void TestSetEndTime_BeforeStartTime() {
        WorkTime w = new WorkTime(new DateTime(2025, 04, 12), new DateTime(2025, 03, 12));
    }
}