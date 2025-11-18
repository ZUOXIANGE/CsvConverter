using CsvGen;

namespace CsvGen.Tests.Models;

[CsvSerializable(HasHeader = true)]
public partial class AllNumericModel
{
    [CsvColumn(0)]
    public sbyte Sb { get; set; }

    [CsvColumn(1)]
    public byte B { get; set; }

    [CsvColumn(2)]
    public short S { get; set; }

    [CsvColumn(3)]
    public ushort Us { get; set; }

    [CsvColumn(4)]
    public int I { get; set; }

    [CsvColumn(5)]
    public uint Ui { get; set; }

    [CsvColumn(6)]
    public long L { get; set; }

    [CsvColumn(7)]
    public ulong Ul { get; set; }

    [CsvColumn(8)]
    public float F { get; set; }

    [CsvColumn(9)]
    public double D { get; set; }

    [CsvColumn(10)]
    public int? Ni { get; set; }

    [CsvColumn(11)]
    public double? Nd { get; set; }

    [CsvColumn(12)]
    public ulong? Nul { get; set; }

    [CsvColumn(13)]
    public byte? Nb { get; set; }
}