namespace LogHound.Core
{
    public class LogEntry{
        public string Ip;
        public DateTimeOffset Time;
        public string Method;
        public string Path;
        public int Status;
    }
}