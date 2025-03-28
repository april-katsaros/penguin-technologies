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
    User u = new Admin("1", "username", "fname", "lname", "they/them", new DateTime(0), "description");
    Review r = new Review(u, "text", 1);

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
    User u = new Admin("1", "username", "fname", "lname", "they/them", new DateTime(0), "description");
    Review r = new Review(u, "thisislongtext", 1);

    int expected = 14;
    int actual = GetBorderLength();

    Assert.AreEqual(expected, actual);
  }

  [TestMethod]
  public void TestGetBorderLength_NameLongest() {
    User u = new Admin("1", "username", "reallylong", "nameguy", "they/them", new DateTime(0), "description");
    Review r = new Review(u, "shorttext", 1);

    int expected = 18;
    int actual = GetBorderLength();
    
    Assert.AreEqual(expected, actual);
  }

  [TestMethod]
  public void TestGetBorderLength_StarRatingLongest() {
    User u = new Admin("1", "username", "a", "b", "they/them", new DateTime(0), "description");
    Review r = new Review(u, "a", 5);

    int expected = 5;
    int actual = GetBorderLength();
    
    Assert.AreEqual(expected, actual);
  }
}