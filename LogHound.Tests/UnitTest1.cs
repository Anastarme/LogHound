<<<<<<< HEAD
﻿using LogHound.Core;

namespace LogHound.Tests
{
    public class UnitTest1
=======
﻿using Xunit;
using LogHound.Core;

namespace LogHound.Tests
{
    public class LogParserTests
>>>>>>> origin/log-parser-tests
    {
        // Проверка корректных строк
        [Theory]
        [InlineData("""192.168.1.1 - - [01/Dec/2026:10:15:32 +0300] "GET /index.html HTTP/1.1" 200 1234""",
            "192.168.1.1", "GET", "/index.html", 200)]
        [InlineData("""10.0.0.1 - - [02/Dec/2026:12:30:45 +0300] "POST /login HTTP/1.1" 404 500""",
            "10.0.0.1", "POST", "/login", 404)]
        public void Parse_ValidLine_ReturnsLogEntry(
            string line, string ip, string method, string path, int status)
        {
            var result = LogParser.Parse(line);

            Assert.NotNull(result);
            Assert.Equal(ip, result.Ip);
            Assert.Equal(method, result.Method);
            Assert.Equal(path, result.Path);
            Assert.Equal(status, result.Status);
        }

        // Проверка пустой строки
        [Fact]
        public void Parse_EmptyLine_ReturnsNull()
        {
            var result = LogParser.Parse("");

            Assert.Null(result);
        }

        // Проверка произвольного текста
        [Theory]
        [InlineData("Hello world")]
        [InlineData("This is not a log")]
        public void Parse_InvalidText_ReturnsNull(string line)
        {
            var result = LogParser.Parse(line);

            Assert.Null(result);
        }

        // Проверка оборванной строки
        [Theory]
        [InlineData("192.168.1.1 - - [01/Dec/2026:10:15:32")]
        [InlineData("""10.0.0.1 - - [02/Dec/2026:12:30:45 +0300] "GET /index.html""")]
        public void Parse_IncompleteLine_ReturnsNull(string line)
        {
            var result = LogParser.Parse(line);

            Assert.Null(result);
        }
    }
}