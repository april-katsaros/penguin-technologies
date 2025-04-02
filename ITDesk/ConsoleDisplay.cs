using System;
using System.Threading;

namespace ITDesk;
/// <summary>
/// Author: April Katsaros
/// This class is used for printing messages to the console
/// </summary>
public class ConsoleDisplay {
    private List<string>? _options;
    public List<string>? Options {
        get => _options;
        set {
            _options = value;
        }
    }

    public ConsoleDisplay() {
        Options = null;
    }

    /// <summary>
    /// Pauses the program for input amount of milliseconds
    /// </summary>
    /// <param name="milliseconds">amount of milliseconds to pause the program for</param>
    public void Sleep(int milliseconds) {
        Thread.Sleep(milliseconds);
    }

    /// <summary>
    /// Clears the console
    /// </summary>
    public void ClearScreen() {
        try {
            Console.Clear();
            Console.WriteLine("\x1b[3J");
        }
        catch (IOException e) {
            Console.WriteLine(e.Message);
        }
    }

    /// <summary>
    /// Clears the Options list to prepare it for new options
    /// </summary>
    public void ClearOptions() {
        Options?.Clear();
    }

    /// <summary>
    /// Displays welcome message to the user
    /// </summary>
    /// <returns></returns>
    public string DisplayWelcome() {
        return "+----------------------------------------+\n" +
            "|                                        |\n" +
            "|    Welcome to Penguin Technologies!    |\n" +
            "|                                        |\n" +
            "+----------------------------------------+";
    }

    public string DisplayOptions() {
        int count = 1;
            string optionsBuilder = "";
            foreach (string option in Options) {
                optionsBuilder += $"\n[{count}] {option}";
                count++;
            }
        return optionsBuilder;
    }
}