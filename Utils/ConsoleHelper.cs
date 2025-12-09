namespace ContactManager.Utils
{
    public static class ConsoleHelper
    {
        public static void PrintTitle(string title)
        {
            Console.WriteLine();
            Console.Write(new string('=',50));
            Console.Write(new string(' ',25));
            Console.WriteLine(title);
            Console.Write(new string('=',50));
            Console.WriteLine();
        }

        public static void PrintSuccess(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            System.Console.WriteLine($"✓ {message}");
            Console.ResetColor();
        }

        public static void PrintError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            System.Console.WriteLine($"✗ {message}");
            Console.ResetColor();
        }

        public static string ReadRequired(string prompt)
        {
            string input;
            do
            {
                System.Console.Write($"{prompt}:");
                input = Console.ReadLine();
                if(string.IsNullOrWhiteSpace(input))
                    PrintError("Entré un texte valide.");
            } while (string.IsNullOrWhiteSpace(input));
            return input;
        }

        public static string ReadOptional(string prompt, string defaultValue)
        {
            System.Console.Write($"{prompt} [{defaultValue}]:");
            string input = Console.ReadLine();
            return string.IsNullOrEmpty(input) ? defaultValue : input;
        }

        public static int ReadInt(string prompt)
        {
            int number;
            string input;
            do
            {
                System.Console.Write($"{prompt}:");
                input = Console.ReadLine();
                if (!int.TryParse(input, out number))
                    PrintError("Erreur lors de la lecture du nombre entré.");
            } while (!int.TryParse(input, out number));
            return number;
        }

        public static void Pause()
        {
            Console.WriteLine("Appuyez sur une touche pour continuer...");
            Console.ReadKey(true);
        }
    }
}