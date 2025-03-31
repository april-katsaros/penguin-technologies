// using System.Xml.Serialization;
// using ITDesk;

// namespace ITDeskTest;
// /// <summary>
// /// Author: April Katsaros
// /// This class holds all necessary tests for the Console Display class
// /// </summary>
// [TestClass]
// public class ConsoleDisplay{
//     /// <summary>
//     /// 
//     /// </summary>
//     [TestMethod]
//     public void TestDisplayOptions() {
//         ConsoleDisplay cd = new ConsoleDisplay();
//         cd.Options = ["exit"];

//         string expected = "\n[1] exit";
//         string actual = cd.DisplayOptions();

//         Assert.AreEqual(expected, actual);
//     }

//     [TestMethod]
//     public void TestClearOptions() {
//         ConsoleDisplay cd = new ConsoleDisplay();
//         cd.Options = ["one", "two"];
//         cd.ClearOptions();

//         string expected =  "";
//         string actual = cd.Options;

//         Assert.AreEqual(expected, actual);
//     }

//     [TestMethod]
//     public void DisplayWelcome() {
//         string expected = @"+---------------------------------------+
//         |                                        |
//         |    Welcome to Penguin Technologies!    |
//         |                                        |
//         +---------------------------------------+";
//         string actual = DisplayWelcome();

//         Assert.AreEqual(expected, actual);
//     }
// }