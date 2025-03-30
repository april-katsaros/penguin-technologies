// using System;
// using System.Threading;

// namespace ITDesk;
// /// <summary>
// /// Author: April Katsaros
// /// This class is used for printing messages to the console
// /// </summary>
// public class ConsoleDisplay {
//     private List<string>? _options;
//     public List<string>? Options {
//         get => _options;
//         set {
//             foreach (string option in value) {
//                 if (option.Trim().Length < 1) {
//                     throw new ArgumentOutOfRangeException("Options list cannot contain an empty value.");
//                 }
//             }
//             _options = value;
//         }
//     }

//     public ConsoleDisplay() {
//         Options = null;
//     }

//     /// <summary>
//     /// Pauses the program for input amount of milliseconds
//     /// </summary>
//     /// <param name="milliseconds">amount of milliseconds to pause the program for</param>
//     public void Sleep(int milliseconds) {
//         Thread.Sleep(milliseconds);
//     }

//     /// <summary>
//     /// Clears the console
//     /// </summary>
//     public void ClearScreen() {
//         Console.Clear();
//     }

//     /// <summary>
//     /// Clears the Options list to prepare it for new options
//     /// </summary>
//     public void ClearOptions() {
//         Options?.Clear();
//     }

//     /// <summary>
//     /// Displays welcome message to the user
//     /// </summary>
//     /// <returns></returns>
//     public static string DisplayWelcome() {
//         return @"+---------------------------------------+
//         |                                        |
//         |    Welcome to Penguin Technologies!    |
//         |                                        |
//         +---------------------------------------+";
//     }

//     public string DisplayOptions() {
//         int count = 1;
//             string optionsBuilder = "";
//             foreach (string option in Options) {
//                 optionsBuilder = $"\n[{count}] {option}";
//                 count++;
//             }
//         return optionsBuilder;
//     }
// }