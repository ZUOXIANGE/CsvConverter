namespace CsvGen;

/// <summary>
/// 将类型标注为可由 CsvGen 源生成器序列化/反序列化的模型。
/// 支持自定义分隔符、引号、是否包含表头以及日期时间格式等选项。
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, Inherited = false, AllowMultiple = false)]
public sealed class CsvSerializableAttribute : Attribute
{
    /// <summary>
    /// 是否包含表头行。默认 true。
    /// </summary>
    public bool HasHeader { get; set; } = true;

    /// <summary>
    /// 字段分隔符。默认 ','。
    /// </summary>
    public char Separator { get; set; } = ',';

    /// <summary>
    /// 字段引号字符。默认 '"'。
    /// </summary>
    public char Quote { get; set; } = '"';

    /// <summary>
    /// DateTime 格式字符串（写入/读取）。为空表示按文化默认格式。
    /// </summary>
    public string? DateTimeFormat { get; set; }

    /// <summary>
    /// DateOnly 格式字符串（写入/读取）。为空表示按文化默认格式。
    /// </summary>
    public string? DateOnlyFormat { get; set; }

    /// <summary>
    /// TimeSpan 格式字符串（写入/读取）。为空表示使用默认 ToString/Parse。
    /// </summary>
    public string? TimeSpanFormat { get; set; }

    /// <summary>
    /// 生成的转换类命名风格（例如：PrefixCsv、SuffixCsvConverter 等）。
    /// </summary>
    public string? NamingStyle { get; set; }

    /// <summary>
    /// 显式指定转换类名称，优先级高于 <see cref="NamingStyle"/>。
    /// </summary>
    public string? ConverterClassName { get; set; }
}