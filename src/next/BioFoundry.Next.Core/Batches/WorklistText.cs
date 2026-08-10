using BioFoundry.Next.Core.Diagnostics;

namespace BioFoundry.Next.Core.Batches;

/// <summary>解析工作单的结果。</summary>
public sealed record WorklistParseResult(
    IReadOnlyList<string> Columns,
    IReadOnlyList<IReadOnlyDictionary<string, string>> Rows,
    IReadOnlyList<BatchIssue> Issues);

/// <summary>
/// 把一张表读成工作单。
/// </summary>
/// <remarks>
/// 实际用法就是从 Excel 里选一片单元格复制，粘进来。所以：
/// <b>制表符和逗号都要认</b>（Excel 复制出来是制表符，导出 CSV 是逗号），
/// 引号里的逗号和换行也要认（备注列里经常有）。
///
/// 这里只管把表读成"列名 → 值"。列名对不对得上配方变量，
/// 是 <see cref="BatchExpander"/> 的事——同一件事只在一个地方判。
/// </remarks>
public static class WorklistText
{
    /// <summary>
    /// 把一张表写成 CSV。
    /// </summary>
    /// <remarks>
    /// 和 <see cref="Parse"/> 成对：导出去在 Excel 里改，改完再导回来。
    /// <b>一律用逗号</b>——制表符那种只在剪贴板里活着，落成文件就该是 CSV。
    ///
    /// 引号规则按 RFC 4180：值里出现逗号、引号、换行，或者首尾带空格时加引号，
    /// 值里的引号翻倍。<b>首尾空格也要引</b>：「 4-溴苯甲醚」和「4-溴苯甲醚」
    /// 在配方里是两个不同的字符串，而 Excel 读 CSV 时默认把前导空格吃掉——
    /// 吃掉之后两边对不上，报出来的却是"配方里没有这个变量"这种指不到点上的话。
    /// </remarks>
    public static string Format(
        IReadOnlyList<string> columns, IEnumerable<IReadOnlyDictionary<string, string>> rows)
    {
        var builder = new System.Text.StringBuilder();

        builder.AppendLine(string.Join(",", columns.Select(Escape)));

        foreach (var row in rows)
        {
            builder.AppendLine(string.Join(",", columns.Select(
                c => Escape(row.TryGetValue(c, out var value) ? value : string.Empty))));
        }

        return builder.ToString();
    }

    private static string Escape(string? value)
    {
        var text = value ?? string.Empty;

        var needsQuotes = text.Length > 0
            && (text.IndexOfAny([',', '"', '\r', '\n']) >= 0
                || char.IsWhiteSpace(text[0])
                || char.IsWhiteSpace(text[^1]));

        // 两头写成字符串字面量而不是字符：char + string 走的是装箱那条重载，
        // 结果对，但读的人得先确认它没走成 int + string。省掉这一步确认。
        return needsQuotes ? "\"" + text.Replace("\"", "\"\"") + "\"" : text;
    }

    public static WorklistParseResult Parse(string? text)
    {
        var issues = new List<BatchIssue>();

        if (string.IsNullOrWhiteSpace(text))
        {
            issues.Add(new BatchIssue(
                IssueSeverity.Error,
                "没有内容可以导入",
                "从 Excel 里选中包含表头的区域复制，然后粘进来"));

            return new WorklistParseResult([], [], issues);
        }

        var separator = PickSeparator(text);
        var table = ReadTable(text, separator);

        if (table.Count == 0)
        {
            issues.Add(new BatchIssue(
                IssueSeverity.Error,
                "读不出任何一行",
                "检查一下粘贴的内容。第一行应该是列名"));

            return new WorklistParseResult([], [], issues);
        }

        var header = table[0].Select(c => c.Trim()).ToList();

        for (var i = 0; i < header.Count; i++)
        {
            if (string.IsNullOrWhiteSpace(header[i]))
            {
                issues.Add(new BatchIssue(
                    IssueSeverity.Error,
                    $"第 {i + 1} 列没有列名",
                    "给它一个列名，或者把这一列删掉再粘一次"));
            }
        }

        var duplicates = header
            .Where(h => !string.IsNullOrWhiteSpace(h))
            .GroupBy(h => h, StringComparer.Ordinal)
            .Where(g => g.Count() > 1)
            .Select(g => g.Key);

        foreach (var name in duplicates)
        {
            issues.Add(new BatchIssue(
                IssueSeverity.Error,
                $"有两列都叫「{name}」",
                "改掉其中一个列名。重名时取哪一列是不确定的",
                null, name));
        }

        if (table.Count == 1)
        {
            issues.Add(new BatchIssue(
                IssueSeverity.Error,
                "只有表头，没有数据行",
                "把数据行一起选上再复制"));

            return new WorklistParseResult(header, [], issues);
        }

        var rows = new List<IReadOnlyDictionary<string, string>>();

        for (var r = 1; r < table.Count; r++)
        {
            var cells = table[r];

            // 整行都是空的就跳过。Excel 复制经常在末尾带上空行，
            // 每一个都报一条错的话，提示区会被淹掉。
            if (cells.All(string.IsNullOrWhiteSpace))
            {
                continue;
            }

            if (cells.Count > header.Count)
            {
                issues.Add(new BatchIssue(
                    IssueSeverity.Error,
                    $"第 {r} 行有 {cells.Count} 个格子，比表头的 {header.Count} 列还多",
                    "多半是某个格子里有逗号却没加引号。检查这一行",
                    rows.Count + 1));
                continue;
            }

            var row = new Dictionary<string, string>(StringComparer.Ordinal);

            for (var c = 0; c < header.Count; c++)
            {
                if (string.IsNullOrWhiteSpace(header[c]))
                {
                    continue;
                }

                var value = c < cells.Count ? cells[c].Trim() : string.Empty;
                if (value.Length > 0)
                {
                    row[header[c]] = value;
                }
            }

            rows.Add(row);
        }

        return new WorklistParseResult(header, rows, issues);
    }

    /// <summary>制表符优先：Excel 直接复制出来的是制表符分隔，而备注里出现逗号很常见。</summary>
    private static char PickSeparator(string text)
        => text.Contains('\t') ? '\t' : ',';

    /// <summary>
    /// 按 RFC 4180 的规矩读：双引号包裹，里面的双引号写两遍，引号里可以有换行。
    /// </summary>
    private static List<List<string>> ReadTable(string text, char separator)
    {
        var table = new List<List<string>>();
        var row = new List<string>();
        var cell = new System.Text.StringBuilder();
        var quoted = false;
        var i = 0;

        void EndCell()
        {
            row.Add(cell.ToString());
            cell.Clear();
        }

        void EndRow()
        {
            EndCell();
            table.Add(row);
            row = new List<string>();
        }

        while (i < text.Length)
        {
            var c = text[i];

            if (quoted)
            {
                if (c == '"')
                {
                    if (i + 1 < text.Length && text[i + 1] == '"')
                    {
                        cell.Append('"');
                        i += 2;
                        continue;
                    }

                    quoted = false;
                    i++;
                    continue;
                }

                cell.Append(c);
                i++;
                continue;
            }

            if (c == '"' && cell.Length == 0)
            {
                quoted = true;
                i++;
                continue;
            }

            if (c == separator)
            {
                EndCell();
                i++;
                continue;
            }

            if (c == '\r')
            {
                i++;
                continue;
            }

            if (c == '\n')
            {
                EndRow();
                i++;
                continue;
            }

            cell.Append(c);
            i++;
        }

        // 最后一行没有换行结尾时补上。空的就不补——
        // 否则每次粘贴都会多出一个全空行。
        if (cell.Length > 0 || row.Count > 0)
        {
            EndRow();
        }

        return table;
    }
}
