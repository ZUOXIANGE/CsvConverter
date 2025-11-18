using System.Globalization;
using CsvGen;
using CsvGen.Tests.Models;
using Xunit;

namespace CsvGen.Tests;

public class BooleanAndCharTests
{
    [Fact]
    public void Bool_And_Char_Roundtrip()
    {
        var items = new[]
        {
            new BoolCharModel { Flag = true, Maybe = null, Letter = 'A', MaybeLetter = null },
            new BoolCharModel { Flag = false, Maybe = true, Letter = 'Z', MaybeLetter = 'y' }
        };
        var options = new CsvOptions { HasHeader = true, Culture = CultureInfo.InvariantCulture };
        var csv = BoolCharModelCsvConverter.ToCsv(items, options);
        var parsed = BoolCharModelCsvConverter.FromCsv(csv, options);
        Assert.Equal(items.Length, parsed.Count);
        Assert.True(parsed[0].Flag);
        Assert.Null(parsed[0].Maybe);
        Assert.Equal('A', parsed[0].Letter);
        Assert.Null(parsed[0].MaybeLetter);
        Assert.False(parsed[1].Flag);
        Assert.True(parsed[1].Maybe!.Value);
        Assert.Equal('Z', parsed[1].Letter);
        Assert.Equal('y', parsed[1].MaybeLetter);
    }

    [Fact]
    public void Char_Invalid_Throws()
    {
        var csv = "Flag,Maybe,Letter,MaybeLetter\ntrue,,AB,";
        var options = new CsvOptions { HasHeader = true };
        Assert.Throws<System.FormatException>(() => BoolCharModelCsvConverter.FromCsv(csv, options));
    }
}