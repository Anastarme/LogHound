using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using LogHound.Core;

int threshold = 5;
int window = 60;
string format = "text";
string? reportPath = null;
string? filePath = null;

HashSet<int> codes = new HashSet<int>();
codes.Add(401);

for (int i = 0; i < args.Length; i++)
{
    if (args[i] == "--format")
    {
        if (i + 1 >= args.Length)
        {
            Console.Error.WriteLine("Не указано значение формата.");
            return 1;
        }

        format = args[++i].ToLower();

        if (format != "text" && format != "json")
        {
            Console.Error.WriteLine("Неизвестный формат. Используйте text или json.");
            return 1;
        }
    }
    else if (args[i] == "--report")
    {
        if (i + 1 >= args.Length)
        {
            Console.Error.WriteLine("Не указан путь к CSV-файлу.");
            return 1;
        }

        reportPath = args[++i];
    }
    else if (args[i].StartsWith("--"))
    {
        Console.Error.WriteLine("Неизвестный параметр: " + args[i]);
        return 1;
    }
    else
    {
        filePath = args[i];
    }
}

if (filePath == null)
{
    Console.WriteLine("Не указан файл.");
    return 1;
}

if (!File.Exists(filePath))
{
    Console.Error.WriteLine("Файл не найден: " + filePath);
    return 1;
}

List<LogEntry> entries = new List<LogEntry>();

int totalLines = 0;
int parsedLines = 0;

foreach (string line in File.ReadLines(filePath))
{
    totalLines++;

    LogEntry? entry = LogParser.Parse(line);

    if (entry != null)
    {
        entries.Add(entry);
        parsedLines++;
    }
}

var findings = new FailedRequestDetector().Detect(
    entries,
    codes,
    threshold,
    TimeSpan.FromSeconds(window)
);

if (reportPath != null)
{
    using (StreamWriter writer = new StreamWriter(reportPath, false, Encoding.UTF8))
    {
        writer.WriteLine("ip,count,first,last");

        foreach (var finding in findings)
        {
            writer.WriteLine(
                $"{finding.Ip},{finding.Count},{finding.First:O},{finding.Last:O}"
            );
        }
    }
}

if (format == "json")
{
    var options = new JsonSerializerOptions
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    var result = findings.Select(f => new
    {
        ip = f.Ip,
        count = f.Count,
        first = f.First.ToString("yyyy-MM-dd'T'HH:mm:sszzz"),
        last = f.Last.ToString("yyyy-MM-dd'T'HH:mm:sszzz")
    });

    Console.WriteLine(JsonSerializer.Serialize(result, options));
}
else
{
    Console.WriteLine($"Всего строк: {totalLines}");
    Console.WriteLine($"Разобрано: {parsedLines}");
    Console.WriteLine($"Не разобрано: {totalLines - parsedLines}");

    Console.WriteLine("Найдено проблемных IP: " + findings.Count);

    foreach (var finding in findings)
    {
        Console.WriteLine(
            $"{finding.Ip} — запросов: {finding.Count}, " +
            $"первый: {finding.First}, последний: {finding.Last}"
        );
    }

    if (reportPath != null)
    {
        Console.WriteLine("CSV-отчёт сохранён: " + reportPath);
    }
}

return 0;