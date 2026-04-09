namespace InventorySystem.UI
{
    public static class ConsoleUI
    {
        private const int Width = 72;

        public static void WriteColored(string text, ConsoleColor color)
        { Console.ForegroundColor = color; Console.Write(text); Console.ResetColor(); }

        public static void WriteLineColored(string text, ConsoleColor color)
        { Console.ForegroundColor = color; Console.WriteLine(text); Console.ResetColor(); }

        public static void DrawLine(char ch = '-')
            => WriteLineColored(new string(ch, Width), ConsoleColor.DarkCyan);

        public static void DrawDoubleLine()
            => WriteLineColored(new string('=', Width), ConsoleColor.Cyan);

        public static void DrawHeader(string title)
        {
            Console.WriteLine();
            DrawDoubleLine();
            string padded = title.ToUpper().PadLeft((Width + title.Length) / 2).PadRight(Width);
            WriteLineColored(padded, ConsoleColor.Cyan);
            DrawDoubleLine();
        }
        public static void DrawSectionTitle(string title)
        {
            Console.WriteLine(); DrawLine();
            WriteLineColored($"  {title}", ConsoleColor.Yellow);
            DrawLine();
        }
        public static void Success(string msg) => WriteLineColored($"\n  [OK] {msg}", ConsoleColor.Green);
        public static void Error(string msg) => WriteLineColored($"\n  [ERROR] {msg}", ConsoleColor.Red);
        public static void Warning(string msg) => WriteLineColored($"\n  [WARNING] {msg}", ConsoleColor.Yellow);
        public static void Info(string msg) => WriteLineColored($"     {msg}", ConsoleColor.Gray);

        public static string Prompt(string label)
        { WriteColored($"  {label}: ", ConsoleColor.White); return Console.ReadLine() ?? string.Empty; }

        public static string PromptPassword(string label = "Password")
        {
            WriteColored($"  {label}: ", ConsoleColor.White);
            string pass = string.Empty; ConsoleKeyInfo key;
            do
            {
                key = Console.ReadKey(true);
                if (key.Key != ConsoleKey.Backspace && key.Key != ConsoleKey.Enter)
                { pass += key.KeyChar; Console.Write("*"); }
                else if (key.Key == ConsoleKey.Backspace && pass.Length > 0)
                { pass = pass[..^1]; Console.Write("\b \b"); }
            } while (key.Key != ConsoleKey.Enter);
            Console.WriteLine(); return pass;
        }
        public static int PromptInt(string label, int min = int.MinValue, int max = int.MaxValue)
        {
            while (true)
            {
                string raw = Prompt(label);
                if (int.TryParse(raw, out int val) && val >= min && val <= max) return val;
                Error($"Please enter a valid integer between {min} and {max}.");
            }
        }
        public static decimal PromptDecimal(string label, decimal min = 0m)
        {
            while (true)
            {
                string raw = Prompt(label);
                if (decimal.TryParse(raw, out decimal val) && val >= min) return val;
                Error($"Please enter a valid decimal value (>= {min}).");
            }
        }
        public static void PressAnyKey()
        { Console.WriteLine(); WriteLineColored("  Press any key to continue...", ConsoleColor.DarkGray); Console.ReadKey(true); }

        public static void MenuItem(int number, string label)
        { WriteColored($"  [{number}] ", ConsoleColor.DarkYellow); Console.WriteLine(label); }

        public static void MenuItemStr(string key, string label)
        { WriteColored($"  [{key}] ", ConsoleColor.DarkYellow); Console.WriteLine(label); }
    }
}