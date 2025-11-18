using System;
using CsvGen;

namespace CsvGen.Tests.Models;

[CsvSerializable(HasHeader = true)]
public partial class GuidModel
{
    [CsvColumn(0)]
    public Guid Id { get; set; }

    [CsvColumn(1)]
    public Guid? Optional { get; set; }
}