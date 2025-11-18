using System;
using CsvGen;

namespace CsvGen.Tests.Models;

[CsvSerializable(HasHeader = true)]
public partial class Person
{
    [CsvColumn(0)]
    public int Id { get; set; }

    [CsvColumn(1)]
    public string Name { get; set; } = string.Empty;

    [CsvColumn(2)]
    public int? Age { get; set; }

    [CsvColumn(3)]
    public DateTime Joined { get; set; }
}