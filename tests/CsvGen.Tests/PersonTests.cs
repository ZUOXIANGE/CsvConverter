using System;
using System.Globalization;
using CsvGen;
using CsvGen.Tests.Models;
using Xunit;

namespace CsvGen.Tests;

public class PersonTests
{
    [Fact]
    public void Roundtrip_ToCsv_Then_FromCsv_Works()
    {
        var people = new[]
        {
            new Person { Id = 1, Name = "Alice", Age = 30, Joined = new DateTime(2020,1,2) },
            new Person { Id = 2, Name = "Bob, Jr.", Age = null, Joined = new DateTime(2021,5,6) },
            new Person { Id = 3, Name = "Charlie \"Chaz\"", Age = 40, Joined = new DateTime(2022,7,8) }
        };

        var options = new CsvOptions { HasHeader = true, Culture = CultureInfo.InvariantCulture };
        var csv = PersonCsvConverter.ToCsv(people, options);
        Assert.Contains("Name", csv);
        var roundtrip = PersonCsvConverter.FromCsv(csv, options);
        Console.WriteLine($"Roundtrip count: {roundtrip.Count}");
        Assert.Equal(3, roundtrip.Count);
        Assert.Equal("Bob, Jr.", roundtrip[1].Name);
        Assert.Null(roundtrip[1].Age);
        Assert.Equal(40, roundtrip[2].Age);
    }

    [Fact]
    public void Parsing_Quoted_Fields_With_Commas_Works()
    {
        var csv = "Id,Name,Age,Joined\n1,\"Doe, John\",,2024-01-01";
        var options = new CsvOptions { HasHeader = true, Culture = CultureInfo.InvariantCulture };
        var list = PersonCsvConverter.FromCsv(csv, options);
        Assert.Single(list);
        Assert.Equal("Doe, John", list[0].Name);
        Assert.Null(list[0].Age);
    }
}