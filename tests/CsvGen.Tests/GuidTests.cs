using System;
using System.Globalization;
using CsvGen;
using CsvGen.Tests.Models;
using Xunit;

namespace CsvGen.Tests;

public class GuidTests
{
    [Fact]
    public void Guid_Roundtrip_With_Nullable()
    {
        var g1 = Guid.NewGuid();
        var items = new[]
        {
            new GuidModel { Id = g1, Optional = null },
            new GuidModel { Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), Optional = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") }
        };
        var options = new CsvOptions { HasHeader = true, Culture = CultureInfo.InvariantCulture };
        var csv = GuidModelCsvConverter.ToCsv(items, options);
        System.Console.WriteLine(csv);
        var parsed = GuidModelCsvConverter.FromCsv(csv, options);
        System.Console.WriteLine(parsed[0].Optional.HasValue);
        System.Console.WriteLine(parsed[0].Optional?.ToString());
        Assert.Equal(items.Length, parsed.Count);
        Assert.Equal(items[0].Id, parsed[0].Id);
        Assert.Null(parsed[0].Optional);
        Assert.Equal(items[1].Optional, parsed[1].Optional);
    }

    [Fact]
    public void Guid_Invalid_Throws()
    {
        var csv = "Id,Optional\nnot-a-guid,";
        var options = new CsvOptions { HasHeader = true, Culture = CultureInfo.InvariantCulture };
        Assert.Throws<FormatException>(() => GuidModelCsvConverter.FromCsv(csv, options));
    }
}