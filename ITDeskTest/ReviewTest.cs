using System.Diagnostics;
using ITDesk;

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
    Client c = new Client("1", "username", "fname", "lname", "they/them", new DateTime(0), "description");
    Review r = new Review(c, "text", 1);

    string expected = "\n---------------\n  fname lname\n  ★\n  text\n---------------";
    string actual = r.ToString();

    Assert.AreEqual(expected, actual);
  }
}