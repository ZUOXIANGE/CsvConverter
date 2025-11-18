namespace CsvGen;

/// <summary>
/// CSV 辅助工具方法。
/// 包含字段转义与表头索引映射构建。
/// </summary>
public static class CsvUtils
{
    /// <summary>
    /// 将字段按 CSV 规则进行转义：
    /// 当字段包含分隔符、引号或换行时，使用引号包裹并将内部引号双写。
    /// </summary>
    public static string Escape(string? field, char sep, char quote)
    {
        if (field is null) return string.Empty;
        bool needQuotes = field.IndexOfAny([sep, quote, '\n', '\r']) >= 0;
        string escaped = field.Replace(quote.ToString(), new string(quote, 2));
        return needQuotes ? quote + escaped + quote : escaped;
    }

    /// <summary>
    /// 构建表头索引映射：将预期列名映射到实际表头的列位置。
    /// 不存在的列映射为 -1。
    /// </summary>
    public static int[] BuildHeaderIndexMap(string[] header, string[] expectedNames, StringComparer comparer)
    {
        var map = new int[expectedNames.Length];
        var lookup = new Dictionary<string, int>(comparer);
        for (int i = 0; i < header.Length; i++)
        {
            lookup[header[i]] = i;
        }
        for (int i = 0; i < expectedNames.Length; i++)
        {
            map[i] = lookup.GetValueOrDefault(expectedNames[i], -1);
        }
        return map;
    }
}