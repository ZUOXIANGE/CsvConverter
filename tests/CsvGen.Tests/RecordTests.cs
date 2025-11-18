using System;
using System.Globalization;
using CsvGen;
using CsvGen.Tests.Models;
using Xunit;

namespace CsvGen.Tests;

public class RecordTests
{
    [Fact]
    public void RecordClass_Positional_Roundtrip_With_Header_Mapping()
    {
        var csv = "Name,Age,Joined,Id\nAlice,30,2024-01-02,1";
        var options = new CsvOptions { HasHeader = true, Culture = CultureInfo.InvariantCulture };
        var list = RecPersonCsvConverter.FromCsv(csv, options);
        Assert.Single(list);
        var p = list[0];
        Assert.Equal(1, p.Id);
        Assert.Equal("Alice", p.Name);
        Assert.Equal(30, p.Age);
        Assert.Equal(new DateOnly(2024, 1, 2), p.Joined);
        Assert.Equal(RecPerson.PersonRole.Unknown, p.Role);

        var csv2 = RecPersonCsvConverter.ToCsv(list, options);
        var again = RecPersonCsvConverter.FromCsv(csv2, options);
        Assert.Single(again);
        Assert.Equal(p.Id, again[0].Id);
        Assert.Equal(p.Name, again[0].Name);
        Assert.Equal(p.Age, again[0].Age);
        Assert.Equal(p.Joined, again[0].Joined);
    }

    [Fact]
    public void RecordStruct_Roundtrip()
    {
        var pts = new[] { new RecPoint(10, 20) { Z = 30 } };
        var options = new CsvOptions { HasHeader = true, Culture = CultureInfo.InvariantCulture };
        var csv = RecPointCsvConverter.ToCsv(pts, options);
        var parsed = RecPointCsvConverter.FromCsv(csv, options);
        Assert.Single(parsed);
        Assert.Equal(10, parsed[0].X);
        Assert.Equal(20, parsed[0].Y);
        Assert.Equal(30, parsed[0].Z);
    }

    [Fact]
    public void ConverterClassName_Custom_Works()
    {
        var items = new[] { new NamedRecord(99, "ok") };
        var options = new CsvOptions { HasHeader = true, Culture = CultureInfo.InvariantCulture };
        var csv = CustomNamedRecordConverter.ToCsv(items, options);
        var parsed = CustomNamedRecordConverter.FromCsv(csv, options);
        Assert.Single(parsed);
        Assert.Equal(99, parsed[0].Code);
        Assert.Equal("ok", parsed[0].Label);
    }

    [Fact]
    public void RecordClass_Enum_CaseInsensitive_Parse()
    {
        var csv = "role,name,id,joined,age\nADMIN,Bob,2,2024-03-04,40";
        var options = new CsvOptions { HasHeader = true, Culture = CultureInfo.InvariantCulture };
        var list = RecPersonCsvConverter.FromCsv(csv, options);
        Assert.Single(list);
        Assert.Equal(RecPerson.PersonRole.Admin, list[0].Role);
    }

    [Fact]
    public void Missing_Header_Assigns_Default_Or_Null_When_Not_Strict()
    {
        var csv = "Name,Joined,Id\nEve,2024-05-06,3";
        var options = new CsvOptions { HasHeader = true, Culture = CultureInfo.InvariantCulture, Strict = false };
        var list = RecPersonCsvConverter.FromCsv(csv, options);
        Assert.Single(list);
        Assert.Null(list[0].Age);
        Assert.Equal(RecPerson.PersonRole.Unknown, list[0].Role);
        Assert.Equal(new DateOnly(2024, 5, 6), list[0].Joined);
    }

    [Fact]
    public void Strict_Mode_Invalid_DateOnly_Throws()
    {
        var csv = "Name,Age,Joined,Id\nZoe,25,not-a-date,7";
        var options = new CsvOptions { HasHeader = true, Culture = CultureInfo.InvariantCulture, Strict = true };
        Assert.Throws<FormatException>(() => RecPersonCsvConverter.FromCsv(csv, options));
    }
}