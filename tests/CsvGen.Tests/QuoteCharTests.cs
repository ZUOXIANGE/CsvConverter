using System.Globalization;
using CsvGen;
using CsvGen.Tests.Models;
using Xunit;

namespace CsvGen.Tests;

public class QuoteCharTests
{
    [Fact]
    public void SingleQuote_As_QuoteChar_Roundtrip()
    {
        var items = new[]
        {
            new Person { Id = 1, Name = "Bob;Ann", Age = null, Joined = new System.DateTime(2024, 1, 2) }
        };
        var options = new CsvOptions { HasHeader = true, Culture = CultureInfo.InvariantCulture, Separator = ';', Quote = '\'' };
        var csv = PersonCsvConverter.ToCsv(items, options);
        Assert.Contains("'Bob;Ann'", csv);
        var parsed = PersonCsvConverter.FromCsv(csv, options);
        Assert.Single(parsed);
        Assert.Equal("Bob;Ann", parsed[0].Name);
    }
}