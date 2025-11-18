using System.Globalization;

namespace CsvGen;

/// <summary>
/// CSV 读写配置项。
/// 可控制分隔符、引号、是否包含表头、文化、裁剪空白以及日期时间格式等行为。
/// </summary>
public sealed class CsvOptions
{
    /// <summary>
    /// 字段分隔符，默认 ','。
    /// </summary>
    public char Separator { get; init; } = ',';

    /// <summary>
    /// 字段引号字符，默认 '"'。
    /// </summary>
    public char Quote { get; init; } = '"';

    /// <summary>
    /// 是否包含表头行，默认 true。
    /// </summary>
    public bool HasHeader { get; init; } = true;

    /// <summary>
    /// 写入/解析时是否对字段进行 Trim（去除首尾空白），默认 true。
    /// </summary>
    public bool TrimWhiteSpace { get; init; } = true;

    /// <summary>
    /// Strict 模式：当为 true 时，遇到无法解析的值将抛出异常；默认 false 表示尽量降级（使用默认值或空）。
    /// </summary>
    public bool Strict { get; init; } = false;

    /// <summary>
    /// 文化信息，用于数值/日期等 ToString/Parse，默认 <see cref="CultureInfo.InvariantCulture"/>。
    /// </summary>
    public CultureInfo Culture { get; init; } = CultureInfo.InvariantCulture;

    /// <summary>
    /// DateTime 格式字符串，空表示按文化默认格式。
    /// </summary>
    public string? DateTimeFormat { get; init; }

    /// <summary>
    /// DateOnly 格式字符串，空表示按文化默认格式。
    /// </summary>
    public string? DateOnlyFormat { get; init; }

    /// <summary>
    /// TimeSpan 格式字符串，空表示使用默认 ToString/Parse。
    /// </summary>
    public string? TimeSpanFormat { get; init; }

    /// <summary>
    /// 默认配置实例。
    /// </summary>
    public static CsvOptions Default { get; } = new CsvOptions();
}