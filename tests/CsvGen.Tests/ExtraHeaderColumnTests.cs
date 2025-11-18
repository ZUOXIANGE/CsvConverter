using System.Globalization;
using CsvGen;
using CsvGen.Tests.Models;
using Xunit;

namespace CsvGen.Tests;

public class ExtraHeaderColumnTests
{
    [Fact]
    public void Extra_Header_Columns_Are_Ignored()
    {
        var csv = "Id,Name,Age,Joined,Extra\n1,Alice,30,2024-01-02,foo";
        var options = new CsvOptions { HasHeader = true, Culture = CultureInfo.InvariantCulture };
        var list = PersonCsvConverter.FromCsv(csv, options);
        Assert.Single(list);
        Assert.Equal("Alice", list[0].Name);
        Assert.Equal(30, list[0].Age);
    }
}