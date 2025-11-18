using CsvGen;

namespace CsvGen.Tests.Models;

[CsvSerializable(HasHeader = true, ConverterClassName = "CustomNamedRecordConverter")]
public partial record class NamedRecord(int Code, string Label);