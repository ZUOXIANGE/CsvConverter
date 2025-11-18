using System.Globalization;
using CsvGen;
using CsvGen.Tests.Models;
using Xunit;

namespace CsvGen.Tests;

public class SeparatorAndTrimTests
{
    [Fact]
    public void Custom_Separator_Escapes_And_Roundtrip()
    {
        var items = new[]
        {
            new Person { Id = 1, Name = "Bob;Ann", Age = null, Joined = new System.DateTime(2024, 1, 2) }
        };
        var options = new CsvOptions { HasHeader = true, Culture = CultureInfo.InvariantCulture, Separator = ';' };
        var csv = PersonCsvConverter.ToCsv(items, options);
        Assert.Contains("\"Bob;Ann\"", csv);
        var parsed = PersonCsvConverter.FromCsv(csv, options);
        Assert.Single(parsed);
        Assert.Equal("Bob;Ann", parsed[0].Name);
    }

    [Fact]
    public void TrimWhiteSpace_True_Parses_Trimmed()
    {
        var csv = "Id,Name,Age,Joined\n1,  Alice  ,  30  ,2024-01-02";
        var options = new CsvOptions { HasHeader = true, Culture = CultureInfo.InvariantCulture, TrimWhiteSpace = true };
        var list = PersonCsvConverter.FromCsv(csv, options);
        Assert.Single(list);
        Assert.Equal("Alice", list[0].Name);
        Assert.Equal(30, list[0].Age);
    }

    [Fact]
    public void TrimWhiteSpace_False_Preserves_Spaces_For_String()
    {
        var csv = "Id,Name,Age,Joined\n1,  Alice  ,30,2024-01-02";
        var options = new CsvOptions { HasHeader = true, Culture = CultureInfo.InvariantCulture, TrimWhiteSpace = false };
        var list = PersonCsvConverter.FromCsv(csv, options);
        Assert.Single(list);
        Assert.Equal("  Alice  ", list[0].Name);
    }
}