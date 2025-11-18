using System;
using CsvGen;

namespace CsvGen.Tests.Models;

[CsvSerializable(HasHeader = true)]
public partial class OptionalTimeModel
{
    [CsvColumn(0)]
    public TimeSpan? MaybeSpan { get; set; }

    [CsvColumn(1)]
    public DateTimeOffset? MaybeOffset { get; set; }
}