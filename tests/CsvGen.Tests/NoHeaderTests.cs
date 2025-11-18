using System;
using System.Globalization;
using System.IO;
using CsvGen;
using CsvGen.Tests.Models;
using Xunit;

namespace CsvGen.Tests;

public class NoHeaderTests
{
    [Fact]
    public void FromCsv_Without_Header_Works()
    {
        var csv = "1,Alice,30,2024-01-02\n2,Bob,,2024-05-06";
        var options = new CsvOptions { HasHeader = false, Culture = CultureInfo.InvariantCulture };
        var list = PersonCsvConverter.FromCsv(csv, options);
        Assert.Equal(2, list.Count);
        Assert.Equal("Alice", list[0].Name);
        Assert.Equal(30, list[0].Age);
        Assert.Null(list[1].Age);
    }

    [Fact]
    public void ReadCsv_Enumerator_Works_With_And_Without_Header()
    {
        var csvWithHeader = "Id,Name,Age,Joined\n1,Alice,30,2024-01-02\n2,Bob,,2024-05-06";
        var options = new CsvOptions { HasHeader = true, Culture = CultureInfo.InvariantCulture };
        using var sr = new StringReader(csvWithHeader);
        var count = 0;
        foreach (var p in PersonCsvConverter.ReadCsv(sr, options)) count++;
        Assert.Equal(2, count);

        var csvNoHeader = "1,Alice,30,2024-01-02\n2,Bob,,2024-05-06";
        var options2 = new CsvOptions { HasHeader = false, Culture = CultureInfo.InvariantCulture };
        using var sr2 = new StringReader(csvNoHeader);
        var count2 = 0;
        foreach (var p in PersonCsvConverter.ReadCsv(sr2, options2)) count2++;
        Assert.Equal(2, count2);
    }
}