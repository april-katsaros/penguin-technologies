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
  /// Tests Review ToString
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
  /// Tests GetBorderLength when the Name is the longest property
  /// </summary>
  [TestMethod]
  public void TestGetBorderLength_NameLongest() {
    Client c = new Client("1", "username", "reallylong", "nameguy", "they/them", new DateTime(0), "description");
    Review r = new Review(c, "shorttext", 1);

    int expected = 18;
    int actual = r.GetBorderLength();

    Assert.AreEqual(expected, actual);
  }

  /// <summary>
  /// Tests GetBorderLength when the Text is the longest property
  /// </summary>
  [TestMethod]
  public void TestGetBorderLength_TextLongest() {
    Client c = new Client("1", "username", "a", "b", "they/them", new DateTime(0), "description");
    Review r = new Review(c, "longtext", 1);

    int expected = 8;
    int actual = r.GetBorderLength();

    Assert.AreEqual(expected, actual);
  }

  /// <summary>
  /// Tests GetBorderLength when the StarRating is the longest property
  /// </summary>
  [TestMethod]
  public void TestGetBorderLength_StarRatingLongest() {
    Client c = new Client("1", "username", "a", "b", "they/them", new DateTime(0), "description");
    Review r = new Review(c, "c", 5);

    int expected = 5;
    int actual = r.GetBorderLength();

    Assert.AreEqual(expected, actual);
  }

  /// <summary>
  /// Tests BuildStarRatingString when the property is a whole number, expected result should be only whole stars
  /// </summary>
  [TestMethod]
  public void TestBuildStarRatingString_WholeNumber() {
    Client c = new Client("1", "username", "fname", "lname", "they/them", new DateTime(0), "description");
    Review r = new Review(c, "text", 3);

    string expected = "★★★";
    string actual = r.BuildStarRatingString();

    Assert.AreEqual(expected, actual);
  }

  /// <summary>
  /// Tests BuildStarRatingString when the property is a decimal, expected result should be only a half star
  /// </summary>
  [TestMethod]
  public void TestBuildStarRatingString_Decimal() {
    Client c = new Client("1", "username", "fname", "lname", "they/them", new DateTime(0), "description");
    Review r = new Review(c, "text", 0.5);

    string expected = "⯨";
    string actual = r.BuildStarRatingString();

    Assert.AreEqual(expected, actual);
  }

  /// <summary>
  /// Tests BuildStarRatingString when the property is a whole number and decimal, expected result should the whole stars with a half star
  /// </summary>
  [TestMethod]
  public void TestBuildStarRatingString_WholeNumberAndDecimal() {
    Client c = new Client("1", "username", "fname", "lname", "they/them", new DateTime(0), "description");
    Review r = new Review(c, "text", 3.5);

    string expected = "★★★⯨";
    string actual = r.BuildStarRatingString();

    Assert.AreEqual(expected, actual);
  }

  /// <summary>
  /// Tests BuildMargin 
  /// </summary>
  [TestMethod]
  public void TestBuildMargin() {
    string expected = "----";
    string actual = Review.BuildMargin(4, '-');

    Assert.AreEqual(expected, actual);
  }

  /// <summary>
  /// Tests BuildBorder
  /// </summary>
  [TestMethod]
  public void TestBuildBorder() {
    Client c = new Client("1", "username", "a", "b", "they/them", new DateTime(0), "description");
    Review r = new Review(c, "c", 1);

    string expected = "-------";
    string actual = r.BuildBorder();

    Assert.AreEqual(expected, actual);
  }

  [TestMethod]
  [ExpectedException(typeof(ArgumentOutOfRangeException),
  "Text cannot exceed 300 characters!")]
  public void TestSetText_TextTooLong() {
    Review r = new Review(null, "oh my goodness this is some really long text and i know i dont have to actually write real text for this but it just feels right so im gonna keep typing until this text is too long i really just wanna crochet right now if im being honest okay i just pasted that into word and it still wasnt long enough so im back to write more", 1);
  }

  [TestMethod]
  [ExpectedException(typeof(ArgumentOutOfRangeException),
  "Star rating must be between 0.5 and 5 stars!")]
  public void TestStarRating_StarRatingTooLow() {
    Review r = new Review(null, "text", 0);
  }

  [TestMethod]
  [ExpectedException(typeof(ArgumentOutOfRangeException),
  "Star rating must be between 0.5 and 5 stars!")]
  public void TestStarRating_StarRatingTooHigh() {
    Review r = new Review(null, "text", 6);
  }
}