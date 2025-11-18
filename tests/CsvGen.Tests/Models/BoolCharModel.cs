using CsvGen;

namespace CsvGen.Tests.Models;

[CsvSerializable(HasHeader = true)]
public partial class BoolCharModel
{
    [CsvColumn(0)]
    public bool Flag { get; set; }

    [CsvColumn(1)]
    public bool? Maybe { get; set; }

    [CsvColumn(2)]
    public char Letter { get; set; }

    [CsvColumn(3)]
    public char? MaybeLetter { get; set; }
}