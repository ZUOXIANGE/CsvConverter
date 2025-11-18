using System.Globalization;
using CsvGen;
using CsvGen.Tests.Models;
using Xunit;

namespace CsvGen.Tests;

public class NullableDateOnlyTests
{
    [Fact]
    public void DateOnly_Nullable_Roundtrip()
    {
        var items = new[]
        {
            new NullableDateOnlyModel { MaybeDate = null, RequiredDate = new System.DateOnly(2024, 6, 7) },
            new NullableDateOnlyModel { MaybeDate = new System.DateOnly(2023, 1, 2), RequiredDate = new System.DateOnly(2024, 6, 7) }
        };
        var options = new CsvOptions { HasHeader = true, Culture = CultureInfo.InvariantCulture, DateOnlyFormat = "yyyy-MM-dd" };
        var csv = NullableDateOnlyModelCsvConverter.ToCsv(items, options);
        System.Console.WriteLine(csv);
        var parsed = NullableDateOnlyModelCsvConverter.FromCsv(csv, options);
        System.Console.WriteLine(parsed[0].MaybeDate.HasValue);
        System.Console.WriteLine(parsed[0].MaybeDate?.ToString());
        Assert.Equal(items.Length, parsed.Count);
        Assert.Null(parsed[0].MaybeDate);
        Assert.Equal(items[1].MaybeDate, parsed[1].MaybeDate);
        Assert.Equal(items[0].RequiredDate, parsed[0].RequiredDate);
    }
}