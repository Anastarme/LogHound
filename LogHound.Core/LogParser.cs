using System;
using System.Globalization;

namespace LogHound.Core
{
    public static class LogParser
    {
        public static LogEntry Parse(string line)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    return null;
                }

                string[] parts = line.Split(
                    new char[] { ' ' },
                    StringSplitOptions.RemoveEmptyEntries);

                if (parts.Length != 10)
                {
                    return null;
                }

                if (parts[1] != "-" || parts[2] != "-" ||
                    !parts[3].StartsWith("[") ||
                    !parts[4].EndsWith("]") ||
                    !parts[5].StartsWith("\"") ||
                    !parts[7].EndsWith("\""))
                {
                    return null;
                }

                string ip = parts[0];

                string date = parts[3].Substring(1) + " " +
                    parts[4].Substring(0, parts[4].Length - 1);

                string method = parts[5].Substring(1);
                string path = parts[6];

                int status;

                if (!int.TryParse(parts[8], out status))
                {
                    return null;
                }

                date = date.Substring(0, date.Length - 2)
                    + ":" + date.Substring(date.Length - 2);

                DateTimeOffset time;

                if (!DateTimeOffset.TryParseExact(
                    date,
                    "dd/MMM/yyyy:HH:mm:ss zzz",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out time))
                {
                    return null;
                }

                return new LogEntry
                {
                    Ip = ip,
                    Time = time,
                    Method = method,
                    Path = path,
                    Status = status
                };
            }
            catch
            {
                return null;
            }
        }
    }
}