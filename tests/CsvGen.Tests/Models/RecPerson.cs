using System;
using CsvGen;

namespace CsvGen.Tests.Models;

[CsvSerializable(HasHeader = true)]
public partial record class RecPerson(int Id, string Name)
{
    [CsvColumn(Name = "Age")]
    public int? Age { get; init; }

    [CsvColumn(Name = "Joined")]
    public DateOnly Joined { get; init; }

    public enum PersonRole
    {
        Unknown,
        User,
        Admin
    }

    [CsvColumn(Name = "Role")]
    public PersonRole Role { get; init; }
}