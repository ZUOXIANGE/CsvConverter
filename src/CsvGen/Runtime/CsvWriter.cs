namespace CsvGen;

/// <summary>
/// CSV 写入器。
/// 提供写入表头与记录的辅助方法，遵循 <see cref="CsvOptions"/> 指定的分隔符与引号规则。
/// </summary>
public static class CsvWriter
{
    /// <summary>
    /// 写入一行表头。
    /// </summary>
    public static void WriteHeader(TextWriter writer, IReadOnlyList<string> columnNames, CsvOptions? options = null)
    {
        options ??= CsvOptions.Default;
        for (int i = 0; i < columnNames.Count; i++)
        {
            if (i > 0) writer.Write(options.Separator);
            writer.Write(CsvUtils.Escape(columnNames[i], options.Separator, options.Quote));
        }
        writer.WriteLine();
    }

    /// <summary>
    /// 写入一条记录（字段数组）。
    /// </summary>
    public static void WriteRecord(TextWriter writer, IReadOnlyList<string?> fields, CsvOptions? options = null)
    {
        options ??= CsvOptions.Default;
        for (int i = 0; i < fields.Count; i++)
        {
            if (i > 0) writer.Write(options.Separator);
            writer.Write(CsvUtils.Escape(fields[i], options.Separator, options.Quote));
        }
        writer.WriteLine();
    }
}