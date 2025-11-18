using System.Globalization;
using CsvGen;
using CsvGen.Tests.Models;
using Xunit;

namespace CsvGen.Tests;

public class CsvReaderLineEndingTests
{
    [Fact]
    public void CRLF_LineEndings_Parse_Correctly()
    {
        var csv = "Id,Name,Age,Joined\r\n1,Alice,30,2024-01-02\r\n2,Bob,,2024-05-06\r\n";
        var options = new CsvOptions { HasHeader = true, Culture = CultureInfo.InvariantCulture };
        var list = PersonCsvConverter.FromCsv(csv, options);
        Assert.Equal(2, list.Count);
        Assert.Equal("Alice", list[0].Name);
        Assert.Null(list[1].Age);
    }
}