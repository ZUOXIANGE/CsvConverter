using CsvGen;

namespace CsvGen.Tests.Models;

[CsvSerializable(HasHeader = true)]
public partial record struct RecPoint(int X, int Y)
{
    public int Z { get; init; }
}