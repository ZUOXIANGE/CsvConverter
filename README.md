# CsvGen

一个将模型类自动生成为 CSV 转换器的 .NET 源生成器与运行时组合项目（单项目）。

## 特色
- 单项目包含运行时与生成器，结构简洁：`src/CsvGen`
- AOT 友好，避免反射；生成静态方法 `ToCsv`、`FromCsv`、`ReadCsv`
- 支持列索引与表头名称映射，不区分大小写
- 支持 `DateTime`、`DateOnly`、`TimeSpan`、`Guid`、枚举、可空类型等常见类型
- 枚举读取大小写不敏感，空字符串解析为默认值
- `DateOnly` 在无格式时按 `Culture` 解析，有格式时按 `ParseExact`

## 安装与使用

在消费项目中：

1. 引用 `CsvGen` 项目（用于运行时）：

```xml
<ItemGroup>
  <ProjectReference Include="..\..\src\CsvGen\CsvGen.csproj" />
  <Analyzer Include="..\..\src\CsvGen\bin\$(Configuration)\netstandard2.0\CsvGen.dll" />
  <!-- 上述 Analyzer 引用指向 CsvGen 的 netstandard2.0 输出，用于启用源生成器 -->
  <!-- 如果你打包成 NuGet，可改为 PackageReference 即可 -->
  
</ItemGroup>
```

2. 在模型上添加属性：

```csharp
using System;
using CsvGen;

[CsvSerializable(HasHeader = true)]
public partial class Person
{
    [CsvColumn(0)]
    public int Id { get; set; }

    [CsvColumn(1)]
    public string Name { get; set; } = string.Empty;

    [CsvColumn(Name = "Age")]
    public int? Age { get; set; }

    [CsvColumn(Name = "Joined")]
    public DateOnly Joined { get; set; }
}
```

3. 使用生成的转换器：

```csharp
var options = new CsvOptions { HasHeader = true, Culture = System.Globalization.CultureInfo.InvariantCulture };
var csv = PersonCsvConverter.ToCsv(items, options);
var list = PersonCsvConverter.FromCsv(csv, options);
```

生成类名称可通过 `CsvSerializableAttribute` 的 `NamingStyle` 或 `ConverterClassName` 控制。

## 常见问题

- 为什么需要同时引用项目和 Analyzer？
  - 运行时（Writer/Reader/Options）需要在消费项目中可用；
  - 生成器必须以 Analyzer 身份参与编译，才能生成代码。

- 如何通过表头映射？
  - 使用 `CsvColumnAttribute(Name = "列名")`，生成器会建立不区分大小写的映射。

- 日期与枚举解析规则是什么？
  - `DateOnly`：无格式时 `DateOnly.Parse(value, options.Culture)`；有格式时 `ParseExact`。
  - 枚举：大小写不敏感；空字符串解析为默认值（可空枚举为 `null`）。

## 许可证

本项目示例仅用于学习与演示，可根据实际需要调整。