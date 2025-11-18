using System;
using CsvGen;

namespace CsvGen.Tests.Models;

[CsvSerializable(HasHeader = true)]
public partial class NullableDateOnlyModel
{
    [CsvColumn(0)]
    public DateOnly? MaybeDate { get; set; }

    [CsvColumn(1)]
    public DateOnly RequiredDate { get; set; }
}