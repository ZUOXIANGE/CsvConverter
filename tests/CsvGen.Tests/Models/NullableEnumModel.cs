using CsvGen;

namespace CsvGen.Tests.Models;

[CsvSerializable(HasHeader = true)]
public partial class NullableEnumModel
{
    public enum Status
    {
        None,
        Ready,
        Done
    }

    [CsvColumn(0)]
    public int Id { get; set; }

    [CsvColumn(Name = "Kind", Index = 1)]
    public Status? Kind { get; set; }
}