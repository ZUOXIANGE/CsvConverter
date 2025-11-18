namespace CsvGen;

/// <summary>
/// CSV 列映射特性。
/// 用于声明模型属性在 CSV 中对应的列索引或列名。
/// <para>
/// - 指定 <see cref="Index"/> 可按列位置映射；
/// - 指定 <see cref="Name"/> 可按表头名称映射（不区分大小写）。
/// 若两者同时提供，生成器会优先使用显式索引排序，但 header 映射仍基于名称。
/// </para>
/// </summary>
[AttributeUsage(AttributeTargets.Property, Inherited = false, AllowMultiple = false)]
public sealed class CsvColumnAttribute : Attribute
{
    /// <summary>
    /// 列索引（从 0 开始）。默认 -1 表示未设置。
    /// </summary>
    public int Index { get; set; } = -1;

    /// <summary>
    /// 列名（用于按表头匹配）。为空表示未设置。
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// 无参构造：不指定索引或名称，由生成器按属性声明顺序自动分配。
    /// </summary>
    public CsvColumnAttribute() { }

    /// <summary>
    /// 指定列索引的构造函数。
    /// </summary>
    /// <param name="index">从 0 开始的列索引，需为非负数。</param>
    public CsvColumnAttribute(int index) => Index = index;

    /// <summary>
    /// 指定列名的构造函数。
    /// </summary>
    /// <param name="name">用于匹配 CSV 表头的列名。</param>
    public CsvColumnAttribute(string name) => Name = name;

    /// <summary>
    /// 同时指定列索引与列名的构造函数。
    /// </summary>
    /// <param name="index">列索引。</param>
    /// <param name="name">表头列名。</param>
    public CsvColumnAttribute(int index, string name)
    {
        Index = index;
        Name = name;
    }
}
