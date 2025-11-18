using System.Globalization;
using CsvGen;
using CsvGen.Tests.Models;
using Xunit;

namespace CsvGen.Tests;

public class NullableEnumTests
{
    [Fact]
    public void NullableEnum_Roundtrip_Empty_And_Value()
    {
        var items = new[]
        {
            new NullableEnumModel { Id = 1, Kind = null },
            new NullableEnumModel { Id = 2, Kind = NullableEnumModel.Status.Ready }
        };
        var options = new CsvOptions { HasHeader = true, Culture = CultureInfo.InvariantCulture };
        var csv = NullableEnumModelCsvConverter.ToCsv(items, options);
        var parsed = NullableEnumModelCsvConverter.FromCsv(csv, options);
        Assert.Equal(items.Length, parsed.Count);
        Assert.Null(parsed[0].Kind);
        Assert.Equal(items[1].Kind, parsed[1].Kind);
    }

    [Fact]
    public void NullableEnum_CaseInsensitive_Parse()
    {
        var csv = "Id,Kind\n3,done";
        var options = new CsvOptions { HasHeader = true, Culture = CultureInfo.InvariantCulture };
        var list = NullableEnumModelCsvConverter.FromCsv(csv, options);
        Assert.Single(list);
        Assert.Equal(NullableEnumModel.Status.Done, list[0].Kind);
    }
}