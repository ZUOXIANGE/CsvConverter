using System;
using System.Globalization;
using CsvGen;
using CsvGen.Tests.Models;
using Xunit;

namespace CsvGen.Tests;

public class OptionalTimeTests
{
    [Fact]
    public void Optional_TimeSpan_And_Offset_Roundtrip()
    {
        var items = new[]
        {
            new OptionalTimeModel { MaybeSpan = null, MaybeOffset = null },
            new OptionalTimeModel { MaybeSpan = TimeSpan.FromMinutes(30), MaybeOffset = new DateTimeOffset(2024, 1, 2, 3, 0, 0, TimeSpan.FromHours(8)) }
        };
        var options = new CsvOptions { HasHeader = true, Culture = CultureInfo.InvariantCulture, TimeSpanFormat = "hh\\:mm" };
        var csv = OptionalTimeModelCsvConverter.ToCsv(items, options);
        var parsed = OptionalTimeModelCsvConverter.FromCsv(csv, options);
        Assert.Equal(items.Length, parsed.Count);
        Assert.Null(parsed[0].MaybeSpan);
        Assert.Null(parsed[0].MaybeOffset);
        Assert.Equal(items[1].MaybeSpan, parsed[1].MaybeSpan);
        Assert.Equal(items[1].MaybeOffset, parsed[1].MaybeOffset);
    }

    [Fact]
    public void Strict_Invalid_TimeSpan_Throws()
    {
        var csv = "MaybeSpan,MaybeOffset\nxx:yy,2024-01-02T03:00:00+08:00";
        var options = new CsvOptions { HasHeader = true, Culture = CultureInfo.InvariantCulture, Strict = true };
        Assert.Throws<FormatException>(() => OptionalTimeModelCsvConverter.FromCsv(csv, options));
    }
}