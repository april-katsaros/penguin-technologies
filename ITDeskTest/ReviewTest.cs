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

  /// <summary>
  /// 
  /// </summary>
  [TestMethod]
  public void TestGetBorderLength_NameLongest() {
    Client c = new Client("1", "username", "reallylong", "nameguy", "they/them", new DateTime(0), "description");
    Review r = new Review(c, "shorttext", 1);

    int expected = 18;
    int actual = r.GetBorderLength();

    Assert.AreEqual(expected, actual);
  }

  [TestMethod]
  public void TestGetBorderLength_TextLongest() {
    Client c = new Client("1", "username", "a", "b", "they/them", new DateTime(0), "description");
    Review r = new Review(c, "longtext", 1);

    int expected = 8;
    int actual = r.GetBorderLength();

    Assert.AreEqual(expected, actual);
  }

  [TestMethod]
  public void TestGetBorderLength_StarRatingLongest() {
    Client c = new Client("1", "username", "a", "b", "they/them", new DateTime(0), "description");
    Review r = new Review(c, "c", 5);

    int expected = 5;
    int actual = r.GetBorderLength();

    Assert.AreEqual(expected, actual);
  }
}