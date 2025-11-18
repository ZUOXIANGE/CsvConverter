using System.Globalization;
using CsvGen;
using CsvGen.Tests.Models;
using Xunit;

namespace CsvGen.Tests;

public class AllNumericTests
{
    [Fact]
    public void All_Numeric_Roundtrip_Invariant()
    {
        var items = new[]
        {
            new AllNumericModel { Sb = -1, B = 255, S = -30000, Us = 60000, I = -2000000000, Ui = 4000000000, L = -9000000000000000000, Ul = 18000000000000000000, F = 1.5f, D = 2.5, Ni = null, Nd = null, Nul = null, Nb = null },
            new AllNumericModel { Sb = 0, B = 0, S = 0, Us = 0, I = 0, Ui = 0, L = 0, Ul = 0, F = 0.0f, D = 0.0, Ni = 123, Nd = 4.5, Nul = 99, Nb = 7 }
        };
        var options = new CsvOptions { HasHeader = true, Culture = CultureInfo.InvariantCulture };
        var csv = AllNumericModelCsvConverter.ToCsv(items, options);
        var parsed = AllNumericModelCsvConverter.FromCsv(csv, options);
        Assert.Equal(items.Length, parsed.Count);
        Assert.Equal(items[0].Sb, parsed[0].Sb);
        Assert.Equal(items[0].B, parsed[0].B);
        Assert.Equal(items[0].S, parsed[0].S);
        Assert.Equal(items[0].Us, parsed[0].Us);
        Assert.Equal(items[0].I, parsed[0].I);
        Assert.Equal(items[0].Ui, parsed[0].Ui);
        Assert.Equal(items[0].L, parsed[0].L);
        Assert.Equal(items[0].Ul, parsed[0].Ul);
        Assert.Equal(items[0].F, parsed[0].F);
        Assert.Equal(items[0].D, parsed[0].D);
        Assert.Null(parsed[0].Ni);
        Assert.Null(parsed[0].Nd);
        Assert.Null(parsed[0].Nul);
        Assert.Null(parsed[0].Nb);
        Assert.Equal(items[1].Ni, parsed[1].Ni);
        Assert.Equal(items[1].Nd, parsed[1].Nd);
        Assert.Equal(items[1].Nul, parsed[1].Nul);
        Assert.Equal(items[1].Nb, parsed[1].Nb);
    }
}