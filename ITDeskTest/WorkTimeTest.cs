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
}