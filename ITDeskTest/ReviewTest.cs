using System.Diagnostics;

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
    Client c = new Admin("1", "username", "fname", "lname", "they/them", new DateTime(0), "description");
    Review r = new Review(c, "text", 1);

    string expected = @"-------------
      fname lname
      ★
      text
    -------------";
    string actual = r.ToString();

    Assert.AreEqual(expected, actual);
  }

  [TestMethod]
  public void TestGetBorderLength_TextLongest() {
    Client c = new Admin("1", "username", "fname", "lname", "they/them", new DateTime(0), "description");
    Review r = new Review(c, "thisislongtext", 1);

    int expected = 14;
    int actual = GetBorderLength();

    Assert.AreEqual(expected, actual);
  }

  [TestMethod]
  public void TestGetBorderLength_NameLongest() {
    Client c = new Admin("1", "username", "reallylong", "nameguy", "they/them", new DateTime(0), "description");
    Review r = new Review(c, "shorttext", 1);

    int expected = 18;
    int actual = GetBorderLength();
    
    Assert.AreEqual(expected, actual);
  }

  [TestMethod]
  public void TestGetBorderLength_StarRatingLongest() {
    Client c = new Admin("1", "username", "a", "b", "they/them", new DateTime(0), "description");
    Review r = new Review(c, "a", 5);

    int expected = 5;
    int actual = GetBorderLength();
    
    Assert.AreEqual(expected, actual);
  }
}