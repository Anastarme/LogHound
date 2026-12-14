namespace LogHound.Core
{
    public class ScanDetector
    {
        public List<Finding> Detect(
            IEnumerable<LogEntry> entries,
            int threshold,
            TimeSpan window)
        {
            List<Finding> findings = new List<Finding>();

            var groups = entries
                .Where(entry => entry.Status == 404)
                .GroupBy(entry => entry.Ip);

            foreach (var group in groups)
            {
                List<LogEntry> sorted = group
                    .OrderBy(entry => entry.Time)
                    .ToList();

                Dictionary<string, int> paths = new Dictionary<string, int>();

                int left = 0;
                int maxCount = 0;

                DateTimeOffset first = sorted[0].Time;
                DateTimeOffset last = sorted[0].Time;

                for (int right = 0; right < sorted.Count; right++)
                {
                    string path = sorted[right].Path;

                    if (!paths.ContainsKey(path))
                    {
                        paths[path] = 0;
                    }

                    paths[path]++;

                    while (left <= right && sorted[right].Time - sorted[left].Time > window)
                    {
                        string oldPath = sorted[left].Path;

                        paths[oldPath]--;

                        if (paths[oldPath] == 0)
                        {
                            paths.Remove(oldPath);
                        }

                        left++;
                    }

                    if (paths.Count > maxCount)
                    {
                        maxCount = paths.Count;
                        first = sorted[left].Time;
                        last = sorted[right].Time;
                    }
                }

                if (maxCount >= threshold)
                {
                    findings.Add(new Finding
                    {
                        Ip = group.Key,
                        Count = maxCount,
                        First = first,
                        Last = last
                    });
                }
            }

            return findings;
        }
    }
}