using System.Globalization;
using CsvGen;
using CsvGen.Tests.Models;
using Xunit;

namespace CsvGen.Tests;

public class NewlineFieldTests
{
    [Fact]
    public void Field_With_Newline_Roundtrip()
    {
        var items = new[]
        {
            new Person { Id = 1, Name = "Line1\nLine2", Age = null, Joined = new System.DateTime(2024, 1, 2) }
        };
        var options = new CsvOptions { HasHeader = true, Culture = CultureInfo.InvariantCulture };
        var csv = PersonCsvConverter.ToCsv(items, options);
        Assert.Contains("\"Line1\nLine2\"", csv);
        var parsed = PersonCsvConverter.FromCsv(csv, options);
        Assert.Single(parsed);
        Assert.Equal("Line1\nLine2", parsed[0].Name);
    }
}