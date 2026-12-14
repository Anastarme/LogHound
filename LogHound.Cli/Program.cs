using System;
using System.IO;
using LogHound.Core;

int threshold = 5;
int window = 60;
string reportPath = null;

HashSet<int> codes = new HashSet<int>();
codes.Add(401);

if (args.Length == 0) {
    Console.WriteLine("Не указан файл.");
    return 1;
}

for (int i = 1; i < args.Length; i++) {
    if (i + 1 >= args.Length) {
        Console.WriteLine("Не указано значение параметра!");
        return 1;
    }

    if (args[i] == "--codes")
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

    else if (args[i] == "--threshold") {
        if (!int.TryParse(args[i + 1], out threshold)) {
            Console.WriteLine("Ошибка: threshold должно быть числом!");
            return 1;
        }
        i++;
    }
    else if (args[i] == "--window") {
        if (!int.TryParse(args[i + 1], out window)) {
            Console.WriteLine("Ошибка: window должно быть числом!");
            return 1;
        }
        i++;
    }
    else if (args[i] == "--report") {
        reportPath = args[i + 1];
        i++;
    }
}

if (threshold < 1) {
    Console.WriteLine("Ошибка: threshold не может быть меньше 1!");
    return 1;
}

List<LogEntry> entries = new List<LogEntry>();

foreach (string line in File.ReadLines(args[0])) {
    LogEntry entry = LogParser.Parse(line);
    if (entry != null) {
        entries.Add(entry);
    }
}

FailedRequestDetector detector = new FailedRequestDetector();

IReadOnlyList<Finding> findings = detector.Detect(
    entries,
    codes,
    threshold,
    TimeSpan.FromSeconds(window));

foreach (Finding finding in findings) {
    Console.WriteLine(
        "IP: " + finding.Ip +
        ", количество: " + finding.Count +
        ", первый запрос: " + finding.First +
        ", последний запрос: " + finding.Last);
}

if (reportPath != null) {
    try {
        using (StreamWriter writer = new StreamWriter(reportPath)) {
            writer.WriteLine("ip,count,first,last");

            foreach (Finding finding in findings) {
                writer.WriteLine(
                    "\"" + finding.Ip + "\"," +
                    finding.Count + "," +
                    "\"" + finding.First.ToString("O") + "\"," +
                    "\"" + finding.Last.ToString("O") + "\"");
            }
        }

        Console.WriteLine("Отчет сохранен: " + reportPath);
    }
    catch (IOException ex) {
        Console.WriteLine("Ошибка записи отчета: " + ex.Message);
        return 1;
    }
    catch (UnauthorizedAccessException ex) {
        Console.WriteLine("Нет доступа к файлу отчета: " + ex.Message);
        return 1;
    }
}

return 0;