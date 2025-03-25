namespace ITDeskTest;
/// <summary>
/// Author: April Katsaros
/// This class holds necessary tests for the Review class
/// </summary>
[TestClass]
public class ReviewTest {
    /// <summary>
    /// 
    /// </summary>
    [TestMethod]
    public void TestToString() {
        Client c = new Admin(1, "test", "test", "test", "test", "test");
        Review r = new Review(c, "test", 1);

        string expected = @"-------------
          test test
          ★
          test
        -------------";
        string actual = r.ToString();

        Assert.IsTrue(expected, actual);
    }
}