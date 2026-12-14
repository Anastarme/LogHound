namespace LogHound.Core
{
    public class FailedRequestDetector
    {
        public IReadOnlyList<Finding> Detect(IEnumerable<LogEntry> entries, ISet<int> codes, int threshold, TimeSpan window)
        {
            if (threshold < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(threshold));
            }

            if (codes.Count == 0)
            {
                return Array.Empty<Finding>();
            }

            var result = new List<Finding>();

            var groups = entries.Where(entry => codes.Contains(entry.Status)).GroupBy(entry => entry.Ip);

            foreach (var group in groups)
            {
                var sortedEntries = group.OrderBy(entry => entry.Time).ToList();

                int left = 0;
                int bestCount = 0;

                DateTimeOffset first = default;
                DateTimeOffset last = default;

                for (int right = 0; right < sortedEntries.Count; right++)
                {
                    while (left <= right && sortedEntries[right].Time - sortedEntries[left].Time > window)
                    {
                        left++;
                    }

                    int count = right - left + 1;

                    if (count > bestCount)
                    {
                        bestCount = count;
                        first = sortedEntries[left].Time;
                        last = sortedEntries[right].Time;
                    }
                }

                if (bestCount >= threshold)
                {
                    result.Add(new Finding
                    {
                        Ip = group.Key,
                        Count = bestCount,
                        First = first,
                        Last = last
                    });
                }
            }
            return result;
        }
    }
}