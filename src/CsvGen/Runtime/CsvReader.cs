namespace CsvGen;

/// <summary>
/// CSV 读取器。
/// 提供从 <see cref="TextReader"/> 流中增量读取记录、读取全部记录以及读取表头的功能。
/// 解析规则支持引号转义（双引号表示转义）与 CRLF/LF 换行。
/// </summary>
public static class CsvReader
{
    /// <summary>
    /// 从文本流中按记录迭代读取字段数组。
    /// 当 <see cref="CsvOptions.HasHeader"/> 为 true 时，首行作为表头不会出现在枚举结果中。
    /// </summary>
    public static IEnumerable<string[]> Read(TextReader reader, CsvOptions? options = null)
    {
        options ??= CsvOptions.Default;
        var sep = options.Separator;
        var quote = options.Quote;
        var fields = new List<string>();
        var sb = new System.Text.StringBuilder();
        bool inQuotes = false;
        int ch;
        bool startOfField = true;

        // 当 HasHeader 为 true 时，首条记录作为表头被跳过。
        bool firstRecord = true;
        var records = new List<string[]>();

        while ((ch = reader.Read()) != -1)
        {
            char c = (char)ch;
            if (inQuotes)
            {
                if (c == quote)
                {
                    int peek = reader.Peek();
                    if (peek == quote)
                    {
                        reader.Read();
                        sb.Append(quote);
                    }
                    else
                    {
                        inQuotes = false;
                    }
                }
                else
                {
                    sb.Append(c);
                }
            }
            else
            {
                if (startOfField && c == quote)
                {
                    inQuotes = true;
                    startOfField = false;
                }
                else if (c == sep)
                {
                    fields.Add(options.TrimWhiteSpace ? sb.ToString().Trim() : sb.ToString());
                    sb.Clear();
                    startOfField = true;
                }
                else if (c == '\r')
                {
                    int peek = reader.Peek();
                    if (peek == '\n') reader.Read();
                    fields.Add(options.TrimWhiteSpace ? sb.ToString().Trim() : sb.ToString());
                    sb.Clear();
                    records.Add(fields.ToArray());
                    fields.Clear();
                    startOfField = true;
                }
                else if (c == '\n')
                {
                    fields.Add(options.TrimWhiteSpace ? sb.ToString().Trim() : sb.ToString());
                    sb.Clear();
                    records.Add(fields.ToArray());
                    fields.Clear();
                    startOfField = true;
                }
                else
                {
                    sb.Append(c);
                    startOfField = false;
                }
            }
        }

        if (sb.Length > 0 || fields.Count > 0)
        {
            fields.Add(options.TrimWhiteSpace ? sb.ToString().Trim() : sb.ToString());
            records.Add(fields.ToArray());
        }

        foreach (var rec in records)
        {
            if (options.HasHeader && firstRecord)
            {
                firstRecord = false;
                continue;
            }
            yield return rec;
        }
    }

    /// <summary>
    /// 读取文本中所有记录并一次性返回。
    /// </summary>
    public static string[][] ReadAll(string text, CsvOptions? options = null)
    {
        using var sr = new StringReader(text);
        return Read(sr, options).ToArray();
    }

    /// <summary>
    /// 读取首行表头并返回各列名称。
    /// </summary>
    public static string[] ReadHeader(TextReader reader, CsvOptions? options = null)
    {
        options ??= CsvOptions.Default;
        var sep = options.Separator;
        var quote = options.Quote;
        var fields = new List<string>();
        var sb = new System.Text.StringBuilder();
        bool inQuotes = false;
        int ch;
        bool startOfField = true;

        while ((ch = reader.Read()) != -1)
        {
            char c = (char)ch;
            if (inQuotes)
            {
                if (c == quote)
                {
                    int peek = reader.Peek();
                    if (peek == quote)
                    {
                        reader.Read();
                        sb.Append(quote);
                    }
                    else
                    {
                        inQuotes = false;
                    }
                }
                else
                {
                    sb.Append(c);
                }
            }
            else
            {
                if (startOfField && c == quote)
                {
                    inQuotes = true;
                    startOfField = false;
                }
                else if (c == sep)
                {
                    fields.Add(options.TrimWhiteSpace ? sb.ToString().Trim() : sb.ToString());
                    sb.Clear();
                    startOfField = true;
                }
                else if (c == '\r')
                {
                    int peek = reader.Peek();
                    if (peek == '\n') reader.Read();
                    fields.Add(options.TrimWhiteSpace ? sb.ToString().Trim() : sb.ToString());
                    sb.Clear();
                    return fields.ToArray();
                }
                else if (c == '\n')
                {
                    fields.Add(options.TrimWhiteSpace ? sb.ToString().Trim() : sb.ToString());
                    sb.Clear();
                    return fields.ToArray();
                }
                else
                {
                    sb.Append(c);
                    startOfField = false;
                }
            }
        }

        if (sb.Length > 0 || fields.Count > 0)
        {
            fields.Add(options.TrimWhiteSpace ? sb.ToString().Trim() : sb.ToString());
        }
        return fields.ToArray();
    }
}