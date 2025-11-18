using System.Globalization;
using CsvGen;
using CsvGen.Tests.Models;
using Xunit;

namespace CsvGen.Tests;

public class DecimalTests
{
    [Fact]
    public void Decimal_Roundtrip_With_Culture()
    {
        var items = new[]
        {
            new DecimalModel { Price = 12.34m, Discount = null },
            new DecimalModel { Price = 1000.5m, Discount = 0.25m }
        };
        var options = new CsvOptions { HasHeader = true, Culture = CultureInfo.InvariantCulture };
        var csv = DecimalModelCsvConverter.ToCsv(items, options);
        var parsed = DecimalModelCsvConverter.FromCsv(csv, options);
        Assert.Equal(items.Length, parsed.Count);
        Assert.Equal(items[0].Price, parsed[0].Price);
        Assert.Null(parsed[0].Discount);
        Assert.Equal(items[1].Discount, parsed[1].Discount);
    }
}