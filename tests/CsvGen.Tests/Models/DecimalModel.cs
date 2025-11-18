using CsvGen;

namespace CsvGen.Tests.Models;

[CsvSerializable(HasHeader = true)]
public partial class DecimalModel
{
    [CsvColumn(0)]
    public decimal Price { get; set; }

    [CsvColumn(1)]
    public decimal? Discount { get; set; }
}