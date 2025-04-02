using System.Xml.Serialization;
using ITDesk;

namespace ITDeskTest;
/// <summary>
/// Author: April Katsaros
/// This class holds all necessary tests for the Console Display class
/// </summary>
[TestClass]
public class ConsoleDisplayTest{
    /// <summary>
    /// Tests the display options method
    /// </summary>
    [TestMethod]
    public void TestDisplayOptions() {
        ConsoleDisplay cd = new ConsoleDisplay();
        cd.Options = ["exit"];

        string expected = "\n[1] exit";
        string actual = cd.DisplayOptions();

        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Tests the clear options method
    /// </summary>
    [TestMethod]
    public void TestClearOptions() {
        ConsoleDisplay cd = new ConsoleDisplay();
        cd.Options = ["one", "two"];
        cd.ClearOptions();

        string expected =  "";
        string actual = cd.DisplayOptions();

        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Tests the display welcome method
    /// </summary>
    [TestMethod]
    public void TestDisplayWelcome() {
        ConsoleDisplay cd = new ConsoleDisplay();
        string expected = "+----------------------------------------+\n" +
            "|                                        |\n" +
            "|    Welcome to Penguin Technologies!    |\n" +
            "|                                        |\n" +
            "+----------------------------------------+";
        string actual = cd.DisplayWelcome();

        Assert.AreEqual(expected, actual);
    }
}