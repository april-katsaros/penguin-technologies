using System.Diagnostics;
using ITDesk;
using ITDesk.UserClasses;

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
    Review r = new Review("fname lname", "text", 1, "id");

    string expected = "\n---------------\n  fname lname\n  ★\n  text\n---------------";
    string actual = r.ToString();

    Assert.AreEqual(expected, actual);
  }

  /// <summary>
  /// Tests GetBorderLength when the Name is the longest property
  /// </summary>
  [TestMethod]
  public void TestGetBorderLength_NameLongest() {
    Review r = new Review("reallylong nameguy", "shorttext", 1, "id");

    int expected = 18;
    int actual = r.GetBorderLength();

    Assert.AreEqual(expected, actual);
  }

  /// <summary>
  /// Tests GetBorderLength when the Text is the longest property
  /// </summary>
  [TestMethod]
  public void TestGetBorderLength_TextLongest() {
    Review r = new Review("a b", "longtext", 1, "id");

    int expected = 8;
    int actual = r.GetBorderLength();

    Assert.AreEqual(expected, actual);
  }

  /// <summary>
  /// Tests GetBorderLength when the StarRating is the longest property
  /// </summary>
  [TestMethod]
  public void TestGetBorderLength_StarRatingLongest() {
    Review r = new Review("a b", "c", 5, "id");

    int expected = 5;
    int actual = r.GetBorderLength();

    Assert.AreEqual(expected, actual);
  }

  /// <summary>
  /// Tests BuildStarRatingString when the property is a whole number, expected result should be only whole stars
  /// </summary>
  [TestMethod]
  public void TestBuildStarRatingString_WholeNumber() {
    Review r = new Review("fnam lname", "text", 3, "id");

    string expected = "★★★";
    string actual = r.BuildStarRatingString();

    Assert.AreEqual(expected, actual);
  }

  /// <summary>
  /// Tests BuildStarRatingString when the property is a decimal, expected result should be only a half star
  /// </summary>
  [TestMethod]
  public void TestBuildStarRatingString_Decimal() {
    Review r = new Review("fname lname", "text", 0.5, "id");

    string expected = "⯨";
    string actual = r.BuildStarRatingString();

    Assert.AreEqual(expected, actual);
  }

  /// <summary>
  /// Tests BuildStarRatingString when the property is a whole number and decimal, expected result should the whole stars with a half star
  /// </summary>
  [TestMethod]
  public void TestBuildStarRatingString_WholeNumberAndDecimal() {
    Review r = new Review("fname lname", "text", 3.5, "id");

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
    Review r = new Review("a b", "c", 1, "id");

    string expected = "-------";
    string actual = r.BuildBorder();

    Assert.AreEqual(expected, actual);
  }

  [TestMethod]
  [ExpectedException(typeof(ArgumentOutOfRangeException),
  "Text cannot exceed 300 characters!")]
  public void TestSetText_TextTooLong() {
    Review r = new Review("name", "oh my goodness this is some really long text and i know i dont have to actually write real text for this but it just feels right so im gonna keep typing until this text is too long i really just wanna crochet right now if im being honest okay i just pasted that into word and it still wasnt long enough so im back to write more", 1, "id");
  }

  [TestMethod]
  [ExpectedException(typeof(ArgumentOutOfRangeException),
  "Star rating must be between 0.5 and 5 stars!")]
  public void TestStarRating_StarRatingTooLow() {
    Review r = new Review("name", "text", 0, "id");
  }

  [TestMethod]
  [ExpectedException(typeof(ArgumentOutOfRangeException),
  "Star rating must be between 0.5 and 5 stars!")]
  public void TestStarRating_StarRatingTooHigh() {
    Review r = new Review("name", "text", 6, "id");
  }
}