using System;
using System.Globalization;
using CsvGen;
using CsvGen.Tests.Models;
using Xunit;

namespace CsvGen.Tests;

public class DateTimeFormatTests
{
    [Fact]
    public void Custom_DateTime_Format_Roundtrip()
    {
        var items = new[]
        {
            new Person { Id = 1, Name = "A", Age = 10, Joined = new DateTime(2024, 1, 2, 3, 4, 5) }
        };
        var options = new CsvOptions { HasHeader = true, Culture = CultureInfo.InvariantCulture, DateTimeFormat = "yyyy/MM/dd HH:mm:ss" };
        var csv = PersonCsvConverter.ToCsv(items, options);
        Assert.Contains("2024/01/02 03:04:05", csv);
        var parsed = PersonCsvConverter.FromCsv(csv, options);
        Assert.Single(parsed);
        Assert.Equal(items[0].Joined, parsed[0].Joined);
    }
}