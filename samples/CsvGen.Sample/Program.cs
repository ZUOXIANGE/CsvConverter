using CsvGen;
using CsvGen.Sample.Models;

var people = new[]
{
    new Person { Id = 1, Name = "Alice", Age = 30, Joined = new DateTime(2020,1,2) },
    new Person { Id = 2, Name = "Bob, Jr.", Age = null, Joined = new DateTime(2021,5,6) },
    new Person { Id = 3, Name = "Charlie \"Chaz\"", Age = 40, Joined = new DateTime(2022,7,8) }
};

var options = new CsvOptions { HasHeader = true, Culture = System.Globalization.CultureInfo.InvariantCulture };
var csv = PersonCsvConverter.ToCsv(people, options);
Console.WriteLine("CSV Output:");
Console.WriteLine(csv);

var filePath = Path.Combine(AppContext.BaseDirectory, $"people-{DateTime.Now.ToFileTime()}.csv");
File.WriteAllText(filePath, csv);
Console.WriteLine($"Saved CSV to: {filePath}");

var roundtrip = PersonCsvConverter.FromCsv(csv, options);
Console.WriteLine($"Parsed {roundtrip.Count} people. First: {roundtrip[0].Name}");

using var reader = File.OpenText(filePath);
var fromFile = new List<Person>(PersonCsvConverter.ReadCsv(reader, options));
Console.WriteLine($"File parsed count: {fromFile.Count}, First: {fromFile[0].Name}");

// Manual CSV parse with quoted field and empty age
var csv2 = "Id,Name,Age,Joined\n1,\"Doe, John\",,2024-01-01";
var list2 = PersonCsvConverter.FromCsv(csv2, options);
Console.WriteLine($"Manual parsed count: {list2.Count}, Name: {list2[0].Name}, Age is null: {list2[0].Age is null}");