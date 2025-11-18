using CsvGen;
using Xunit;

namespace CsvGen.Tests;

public class CsvReaderHelpersTests
{
    [Fact]
    public void ReadAll_Skips_Header_When_HasHeader_True()
    {
        var text = "A,B\n1,2\n3,4";
        var records = CsvReader.ReadAll(text, new CsvOptions { HasHeader = true });
        Assert.Equal(2, records.Length);
        Assert.Equal(new[] { "1", "2" }, records[0]);
        Assert.Equal(new[] { "3", "4" }, records[1]);
    }
}