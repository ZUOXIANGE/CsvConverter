using System;
using CsvGen;

namespace CsvGen.Tests.Models;

[CsvSerializable(HasHeader = true)]
public partial class EventRecord
{
    [CsvColumn(Name = "EventId", Index = 0)]
    public int EventId { get; set; }

    [CsvColumn(Name = "Start", Index = 1)]
    public DateOnly Start { get; set; }

    [CsvColumn(Name = "Duration", Index = 2)]
    public TimeSpan Duration { get; set; }

    [CsvColumn(Name = "Offset", Index = 3)]
    public DateTimeOffset Offset { get; set; }
}