using System;
using System.Globalization;
using CsvGen;
using CsvGen.Tests.Models;
using Xunit;

namespace CsvGen.Tests;

public class EventRecordTests
{
    [Fact]
    public void Read_By_Header_Names_With_Shuffled_Order_Works()
    {
        var csv = "Duration,Offset,Start,EventId\n01:30:00,2024-02-03T10:30:00+02:00,2024-02-01,42";
        var options = new CsvOptions { HasHeader = true, Culture = CultureInfo.InvariantCulture };
        var list = EventRecordCsvConverter.FromCsv(csv, options);
        Assert.Single(list);
        var e = list[0];
        Assert.Equal(42, e.EventId);
        Assert.Equal(new DateOnly(2024, 2, 1), e.Start);
        Assert.Equal(TimeSpan.FromHours(1.5), e.Duration);
        Assert.Equal(new DateTimeOffset(2024, 2, 3, 10, 30, 0, TimeSpan.FromHours(2)), e.Offset);
    }

    [Fact]
    public void Formatting_DateOnly_And_TimeSpan_Works_Roundtrip()
    {
        var e = new EventRecord
        {
            EventId = 7,
            Start = new DateOnly(2024, 12, 31),
            Duration = TimeSpan.FromMinutes(45),
            Offset = new DateTimeOffset(2025, 1, 1, 8, 0, 0, TimeSpan.FromHours(9))
        };
        var options = new CsvOptions { HasHeader = true, Culture = CultureInfo.InvariantCulture, DateOnlyFormat = "yyyy/MM/dd", TimeSpanFormat = "hh\\:mm" };
        var csv = EventRecordCsvConverter.ToCsv(new[] { e }, options);
        Assert.Contains("yyyy", options.DateOnlyFormat);
        Assert.Contains("/", csv);
        Assert.Contains("08:00:00+09:00", EventRecordCsvConverter.ToCsv(new[] { e }, new CsvOptions { HasHeader = true, Culture = CultureInfo.InvariantCulture }));
        var parsed = EventRecordCsvConverter.FromCsv(csv, options);
        Assert.Single(parsed);
        Assert.Equal(e.Start, parsed[0].Start);
        Assert.Equal(e.Duration, parsed[0].Duration);
    }

    [Fact]
    public void Strict_Mode_Invalid_TimeSpan_Throws()
    {
        var csv = "Duration,Offset,Start,EventId\nzz:zz,2024-02-03T10:30:00+02:00,2024-02-01,42";
        var options = new CsvOptions { HasHeader = true, Culture = CultureInfo.InvariantCulture, Strict = true };
        Assert.Throws<FormatException>(() => EventRecordCsvConverter.FromCsv(csv, options));
    }
}