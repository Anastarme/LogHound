using System;
using System.IO;
using LogHound.Core;

namespace LogHound.Cli
{
    internal class Program
    {
        static int Main(string[] args)
        {
            if (args.Length == 0)
            {
                Console.WriteLine("Не указан путь к файлу.");
                return 1;
            }

            string filePath = args[0];

            if (!File.Exists(filePath))
            {
                Console.WriteLine("Файл не найден.");
                return 1;
            }

            int total = 0;
            int parsed = 0;
            int notParsed = 0;

            try
            {
                foreach (string line in File.ReadLines(filePath))
                {
                    total++;

                    if (LogParser.Parse(line) != null)
                    {
                        parsed++;
                    }
                    else
                    {
                        notParsed++;
                    }
                }
            }
            catch (Exception)
            {
                Console.WriteLine("Не удалось прочитать файл.");
                return 1;
            }

            Console.WriteLine($"Всего строк: {total}");
            Console.WriteLine($"Разобрано: {parsed}");
            Console.WriteLine($"Не разобрано: {notParsed}");

            return 0;
        }
    }
}