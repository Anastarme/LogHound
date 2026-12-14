using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace LogHound.Generator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            if (args.Length < 2 || args.Length > 3)
            {
                Console.WriteLine("Usage: LogHound.Generator <path> <count> [seed]");
                return;
            }

            string filePath = args[0];

            if (!int.TryParse(args[1], out int count) || count < 8)
            {
                Console.WriteLine("Количество строк должно быть не меньше 8.");
                return;
            }

            Random random;

            if (args.Length == 3)
            {
                if (!int.TryParse(args[2], out int seed))
                {
                    Console.WriteLine("Seed должен быть числом.");
                    return;
                }

                random = new Random(seed);
            }
            else
            {
                random = new Random();
            }

            List<string> ips = new List<string>();

            int ipCount = random.Next(20, 31);

            for (int i = 1; i <= ipCount; i++)
            {
                ips.Add("192.168.1." + i);
            }

            string[] methods = { "GET", "POST", "PUT", "DELETE" };
            string[] paths = { "/index.html", "/about", "/login", "/admin", "/api/users" };

            List<string> logs = new List<string>();

            DateTime startTime = new DateTime(2026, 12, 1, 10, 0, 0);
            string attackIp = ips[0];

            for (int i = 0; i < count; i++)
            {
                string ip;
                string method;
                string path;
                int status;
                int size;

                if (i < 8)
                {
                    ip = attackIp;
                    method = "POST";
                    path = "/login";
                    status = 401;
                    size = 512;
                }
                else
                {
                    ip = ips[random.Next(ips.Count)];
                    method = methods[random.Next(methods.Length)];
                    path = paths[random.Next(paths.Length)];

                    if (random.Next(100) < 80)
                    {
                        status = 200;
                    }
                    else
                    {
                        int[] otherStatuses = { 201, 301, 403, 404, 500 };
                        status = otherStatuses[random.Next(otherStatuses.Length)];
                    }

                    size = random.Next(100, 2001);
                }

                DateTime time = startTime.AddSeconds(i);

                string line =
                    ip + " - - [" +
                    time.ToString("dd/MMM/yyyy:HH:mm:ss", CultureInfo.InvariantCulture) +
                    " +0300] \"" +
                    method + " " + path + " HTTP/1.1\" " +
                    status + " " + size;

                logs.Add(line);
            }

            File.WriteAllLines(filePath, logs);

            Console.WriteLine("Generated " + count + " log entries.");
        }
    }
}