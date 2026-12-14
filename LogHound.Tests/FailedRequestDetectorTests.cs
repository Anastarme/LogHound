using System;
using System.Collections.Generic;
using LogHound.Core;
using Xunit;

namespace LogHound.Tests
{
public class FailedRequestDetectorTests
{
private readonly FailedRequestDetector detector = new FailedRequestDetector();

    private LogEntry CreateEntry(string ip, int status, int seconds)
    {
        return new LogEntry
        {
            Ip = ip,
            Status = status,
            Time = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero)
                .AddSeconds(seconds)
        };
    }

    
    [Fact]
    public void Detect_ExactlyThresholdEntries_FindsAttack()
    {
        List<LogEntry> entries = new List<LogEntry>
        {
            CreateEntry("10.0.0.1", 401, 0),
            CreateEntry("10.0.0.1", 401, 10),
            CreateEntry("10.0.0.1", 401, 20)
        };

        IReadOnlyList<Finding> result = detector.Detect(
            entries, new HashSet<int> { 401 }, 3, TimeSpan.FromSeconds(60));

        Assert.Single(result);
        Assert.Equal(3, result[0].Count);
    }

    
    [Fact]
    public void Detect_LessThanThreshold_DoesNotFindAttack()
    {
        List<LogEntry> entries = new List<LogEntry>
        {
            CreateEntry("10.0.0.1", 401, 0),
            CreateEntry("10.0.0.1", 401, 10)
        };

        IReadOnlyList<Finding> result = detector.Detect(
            entries, new HashSet<int> { 401 }, 3, TimeSpan.FromSeconds(60));

        Assert.Empty(result);
    }

    
    [Fact]
    public void Detect_EntriesOutsideWindow_DoesNotFindAttack()
    {
        List<LogEntry> entries = new List<LogEntry>
        {
            CreateEntry("10.0.0.1", 401, 0),
            CreateEntry("10.0.0.1", 401, 30),
            CreateEntry("10.0.0.1", 401, 70)
        };

        IReadOnlyList<Finding> result = detector.Detect(
            entries, new HashSet<int> { 401 }, 3, TimeSpan.FromSeconds(60));

        Assert.Empty(result);
    }

    
    [Fact]
    public void Detect_TwoIps_FindsAttackOnlyForOneIp()
    {
        List<LogEntry> entries = new List<LogEntry>
        {
            CreateEntry("10.0.0.1", 401, 0),
            CreateEntry("10.0.0.1", 401, 10),
            CreateEntry("10.0.0.1", 401, 20),
            CreateEntry("10.0.0.2", 401, 0),
            CreateEntry("10.0.0.2", 401, 10)
        };

        IReadOnlyList<Finding> result = detector.Detect(
            entries, new HashSet<int> { 401 }, 3, TimeSpan.FromSeconds(60));

        Assert.Single(result);
        Assert.Equal("10.0.0.1", result[0].Ip);
    }

    
    [Fact]
    public void Detect_UnsortedEntries_FindsAttack()
    {
        List<LogEntry> entries = new List<LogEntry>
        {
            CreateEntry("10.0.0.1", 401, 20),
            CreateEntry("10.0.0.1", 401, 0),
            CreateEntry("10.0.0.1", 401, 10)
        };

        IReadOnlyList<Finding> result = detector.Detect(
            entries, new HashSet<int> { 401 }, 3, TimeSpan.FromSeconds(60));

        Assert.Single(result);
        Assert.Equal(3, result[0].Count);
    }

    
    [Fact]
    public void Detect_DifferentCodes_CountsOnlySelectedCodes()
    {
        List<LogEntry> entries = new List<LogEntry>
        {
            CreateEntry("10.0.0.1", 401, 0),
            CreateEntry("10.0.0.1", 403, 10)
        };

        IReadOnlyList<Finding> bothCodes = detector.Detect(
            entries, new HashSet<int> { 401, 403 }, 2, TimeSpan.FromSeconds(60));

        IReadOnlyList<Finding> only401 = detector.Detect(
            entries, new HashSet<int> { 401 }, 2, TimeSpan.FromSeconds(60));

        Assert.Single(bothCodes);
        Assert.Empty(only401);
    }
}
}