using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PL.Helpers
{
    public static class ConsoleHelper
    {
        public static void Success(string msg) => WriteColor(msg, ConsoleColor.Green);
        public static void Error(string msg) => WriteColor(msg, ConsoleColor.Red);
        public static void Info(string msg) => WriteColor(msg, ConsoleColor.Cyan);

        private static void WriteColor(string msg, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(msg);
            Console.ResetColor();
        }

        public static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey();
        }

        public static void ShowList<T>(string title, IEnumerable<T> items, Func<T, string> formatter)
        {
            Console.WriteLine($"--- {title} ---");
            foreach (var item in items)
                Console.WriteLine(formatter(item));
        }
    }
}
