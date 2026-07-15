using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Text;

class Program
{
    static List<(int score, DateTime timestamp, int attempts)> leaderboard = new();

    // Word categories with variety
    static Dictionary<string, string[]> categories = new()
    {
        { "[FRUIT] Fruits", new[] { "apple", "banana", "cherry", "grape", "lemon", "orange", "mango", "pear", "kiwi", "peach", "plum", "melon" } },
        { "[ANIMAL] Animals", new[] { "elephant", "giraffe", "zebra", "leopard", "penguin", "dolphin", "kangaroo", "cheetah", "porcupine", "hedgehog" } },
        { "[SPORT] Sports", new[] { "basketball", "football", "tennis", "cricket", "badminton", "hockey", "wrestling", "swimming", "golf", "bowling" } },
        { "[WORLD] Countries", new[] { "france", "japan", "brazil", "australia", "canada", "germany", "italy", "spain", "egypt", "norway" } },
        { "[FILM] Movies", new[] { "titanic", "avatar", "inception", "matrix", "terminator", "jaws", "alien", "gremlins", "superman", "batman" } },
        { "[FOOD] Food", new[] { "pizza", "burger", "pasta", "sushi", "taco", "salad", "soup", "steak", "sandwich", "waffle" } },
        { "[NATURE] Nature", new[] { "mountain", "forest", "river", "ocean", "valley", "desert", "glacier", "volcano", "canyon", "plateau" } },
        { "[TECH] Technology", new[] { "keyboard", "monitor", "printer", "tablet", "laptop", "router", "scanner", "speaker", "camera", "microphone" } }
    };

    static void Main()
    {
        // Force UTF-8 for console
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        // Try to enable ANSI escape sequences on Windows
        if (OperatingSystem.IsWindows())
        {
            try
            {
                var handle = GetStdHandle(-11);
                if (GetConsoleMode(handle, out uint mode))
                {
                    const uint ENABLE_VIRTUAL_TERMINAL_PROCESSING = 0x0004;
                    const uint DISABLE_NEWLINE_AUTO_RETURN = 0x0008;
                    mode |= ENABLE_VIRTUAL_TERMINAL_PROCESSING | DISABLE_NEWLINE_AUTO_RETURN;
                    SetConsoleMode(handle, mode);
                }
            }
            catch { }
        }

        Console.Clear();
        DisplayWelcomeScreen();

        bool playAgain = true;

        while (playAgain)
        {
            PlayRound();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n" + Box(50, "═"));
            Console.Write("Play again? (y/n): ");
            Console.ResetColor();
            string response = Console.ReadLine()?.ToLower() ?? "n";
            playAgain = response == "y" || response == "yes";
            Console.WriteLine();
        }

        DisplayExitScreen();
    }

    static void DisplayWelcomeScreen()
    {
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine(Box(60, "═"));
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("║" + CenterText("*** WELCOME TO WORD GUESSING GAME ***", 58) + "║");
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine(Box(60, "═"));
        Console.ResetColor();
        Console.WriteLine();

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("  [*] HOW TO PLAY:");
        Console.WriteLine("  • You have 5 attempts to guess the secret word");
        Console.WriteLine("  • After a wrong guess, you'll get a helpful hint");
        Console.WriteLine("  • Correct guess = +10 points | Wrong guess = -1 point");
        Console.WriteLine("  • Try to get the highest score and reach the leaderboard!");
        Console.ResetColor();
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("  Let's begin...\n");
        Console.ResetColor();
        Sleep(1000);
    }

    static void DisplayExitScreen()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine(Box(60, "═"));
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("║" + CenterText("*** THANKS FOR PLAYING! ***", 58) + "║");
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine(Box(60, "═"));
        Console.ResetColor();
        Console.WriteLine();

        if (leaderboard.Count > 0)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("  [TOP] FINAL LEADERBOARD:\n");
            Console.ResetColor();
            DisplayLeaderboard();
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("  No scores recorded. Better luck next time!\n");
            Console.ResetColor();
        }
    }

    static void PlayRound()
    {
        Console.Clear();

        // Select category
        string selectedCategory = SelectCategory();
        string[] wordsInCategory = categories[selectedCategory];

        Random rand = new Random();
        string secret = wordsInCategory[rand.Next(wordsInCategory.Length)];

        int score = 0;
        int attempts = 0;
        int maxAttempts = 5;
        bool wordGuessed = false;
        DateTime startTime = DateTime.Now;

        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine(Box(70, "═"));
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("║" + CenterText("*** NEW GAME - GUESS THE WORD! ***", 68) + "║");
        Console.ForegroundColor = ConsoleColor.Blue;
        Console.WriteLine("║" + CenterText($"Category: {selectedCategory}", 68) + "║");
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine(Box(70, "═"));
        Console.ResetColor();
        Console.WriteLine($"\n  [TIME] You have {maxAttempts} attempts to guess the secret word.\n");

        while (attempts < maxAttempts)
        {
            // Draw attempt bar
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.Write($"  Attempt [{attempts + 1}/{maxAttempts}] ");
            DrawProgressBar(attempts, maxAttempts);
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("  [>>] Enter your guess: ");
            Console.ResetColor();
            string guess = Console.ReadLine()?.ToLower().Trim() ?? "";

            // Validate input
            if (string.IsNullOrEmpty(guess))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("  [X] Please enter a valid guess.\n");
                Console.ResetColor();
                continue;
            }

            attempts++;

            if (guess == secret)
            {
                score += 10;
                wordGuessed = true;
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("  [OK] CORRECT! You found it! ***");
                Console.WriteLine($"  The word was: '{secret.ToUpper()}'\n");
                Console.ResetColor();
                break;
            }
            else
            {
                score -= 1;
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"  [X] Wrong! ");
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"  [!] Hint: Starts with '{secret[0].ToString().ToUpper()}' | {secret.Length} letters long");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"  [$] Current Score: {score}\n");
                Console.ResetColor();
            }
        }

        if (attempts == maxAttempts && !wordGuessed)
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"  [:(] Game Over! You've used all {maxAttempts} attempts.");
            Console.WriteLine($"  The word was: '{secret.ToUpper()}'\n");
            Console.ResetColor();
        }

        TimeSpan duration = DateTime.Now - startTime;

        // Summary box
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("  " + new string('─', 54));
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("  [$] ROUND SUMMARY");
        Console.ResetColor();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("  " + new string('─', 54));
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"  [*] Final Score: {score,-40}");
        Console.WriteLine($"  [>>] Attempts Used: {attempts,-38}");
        Console.WriteLine($"  [TIME] Time Taken: {duration.TotalSeconds:F1} seconds");
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("  " + new string('─', 54));
        Console.ResetColor();
        Console.WriteLine();

        // Add to leaderboard
        leaderboard.Add((score, DateTime.Now, attempts));
        leaderboard = leaderboard.OrderByDescending(x => x.score).Take(5).ToList();

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("  [TOP] TOP 5 SCORES\n");
        Console.ResetColor();
        DisplayLeaderboard();
    }

    static string SelectCategory()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine(Box(60, "═"));
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("║" + CenterText("[SELECT A CATEGORY]", 58) + "║");
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine(Box(60, "═"));
        Console.ResetColor();
        Console.WriteLine();

        List<string> categoryList = categories.Keys.ToList();
        int selectedIndex = 0;

        while (true)
        {
            Console.SetCursorPosition(0, 5);
            ClearLines(20);

            for (int i = 0; i < categoryList.Count; i++)
            {
                Console.SetCursorPosition(0, 5 + i);
                if (i == selectedIndex)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.Write("  >> ");
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.Write("    ");
                }
                Console.WriteLine(categoryList[i]);
                Console.ResetColor();
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.SetCursorPosition(0, 5 + categoryList.Count + 1);
            Console.WriteLine("\n  [UP] UP | [DOWN] DOWN | ENTER to Select\n");
            Console.ResetColor();

            ConsoleKeyInfo key = Console.ReadKey(true);

            if (key.Key == ConsoleKey.UpArrow)
                selectedIndex = (selectedIndex - 1 + categoryList.Count) % categoryList.Count;
            else if (key.Key == ConsoleKey.DownArrow)
                selectedIndex = (selectedIndex + 1) % categoryList.Count;
            else if (key.Key == ConsoleKey.Enter)
                break;
        }

        return categoryList[selectedIndex];
    }

    static void ClearLines(int count)
    {
        for (int i = 0; i < count; i++)
        {
            Console.WriteLine(new string(' ', Console.WindowWidth));
        }
    }

    static void DisplayLeaderboard()
    {
        if (leaderboard.Count == 0)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("  No scores yet. Play a round!\n");
            Console.ResetColor();
            return;
        }

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("  " + new string('─', 54));
        Console.ResetColor();

        for (int i = 0; i < leaderboard.Count; i++)
        {
            var (score, timestamp, attempts) = leaderboard[i];

            // Color code based on rank
            ConsoleColor rankColor = i switch
            {
                0 => ConsoleColor.Yellow,  // Gold
                1 => ConsoleColor.Gray,    // Silver
                2 => ConsoleColor.DarkYellow, // Bronze
                _ => ConsoleColor.White
            };

            Console.ForegroundColor = rankColor;
            string medal = i switch
            {
                0 => "[1]",  // Gold medal
                1 => "[2]",  // Silver medal
                2 => "[3]",  // Bronze medal
                _ => "   "
            };

            Console.Write($"  {medal} #{i + 1}  ");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write($"Score: {score,3}  ");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write($"Attempts: {attempts}  ");
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine($"Time: {timestamp:HH:mm:ss}");
            Console.ResetColor();
        }

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("  " + new string('─', 54) + "\n");
        Console.ResetColor();
    }

    // Helper function to create a box border
    static string Box(int width, string character)
    {
        return "╔" + new string(character[0], width - 2) + "╗";
    }

    // Center text within a given width
    static string CenterText(string text, int width)
    {
        int padding = (width - text.Length) / 2;
        return new string(' ', padding) + text + new string(' ', width - padding - text.Length);
    }

    // Draw a visual progress bar
    static void DrawProgressBar(int current, int max)
    {
        int barWidth = 20;
        int filled = (int)((current / (double)max) * barWidth);
        Console.ForegroundColor = ConsoleColor.Green;
        Console.Write("[");
        for (int i = 0; i < barWidth; i++)
        {
            if (i < filled)
                Console.Write("█");
            else
                Console.Write("░");
        }
        Console.WriteLine("]");
        Console.ResetColor();
    }

    // Helper for small delays
    static void Sleep(int ms) => System.Threading.Thread.Sleep(ms);

    [System.Runtime.InteropServices.DllImport("kernel32.dll", SetLastError = true)]
    static extern IntPtr GetStdHandle(int nStdHandle);

    [System.Runtime.InteropServices.DllImport("kernel32.dll", SetLastError = true)]
    static extern bool GetConsoleMode(IntPtr hConsoleHandle, out uint lpMode);

    [System.Runtime.InteropServices.DllImport("kernel32.dll", SetLastError = true)]
    static extern bool SetConsoleMode(IntPtr hConsoleHandle, uint dwMode);
}
