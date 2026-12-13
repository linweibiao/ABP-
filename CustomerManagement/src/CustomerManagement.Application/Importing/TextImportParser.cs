using System.Text;

namespace CustomerManagement.Application.Importing;

// 文本解析器：TXT 按行解析；CSV 先探测分隔符（逗号/制表符），
// 支持引号包裹字段（含引号转义 ""），再按表格解析。
public class TextImportParser : IImportParser
{
    private readonly CustomerParser _parser;

    public TextImportParser(CustomerParser parser)
    {
        _parser = parser;
    }

    public string Name => "TXT";
    public string[] Extensions => new[] { ".txt", ".csv" };

    public ImportParseResult Parse(Stream stream, string fileName)
    {
        using var reader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true, leaveOpen: true);
        var text = reader.ReadToEnd();
        var ext = Path.GetExtension(fileName).ToLowerInvariant();

        if (ext == ".csv")
        {
            var delimiter = DetectDelimiter(text);
            var result = _parser.ParseRows(ParseDelimited(text, delimiter), Name);

            if (result.Rows.Count == 0 && result.Problems.Count == 0)
                return _parser.ParseLines(SplitLines(text), Name);

            return result;
        }

        return _parser.ParseLines(SplitLines(text), Name);
    }

    private static List<string> SplitLines(string text)
        => text.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n').ToList();

    private static char DetectDelimiter(string text)
    {
        var firstLine = SplitLines(text).FirstOrDefault() ?? string.Empty;
        var comma = firstLine.Count(c => c == ',');
        var tab = firstLine.Count(c => c == '\t');
        return tab > comma ? '\t' : ',';
    }

    private static List<string[]> ParseDelimited(string text, char delimiter)
    {
        var rows = new List<string[]>();
        var cells = new List<string>();
        var field = new StringBuilder();
        var inQuotes = false;

        for (var i = 0; i < text.Length; i++)
        {
            var c = text[i];

            if (inQuotes)
            {
                if (c == '"')
                {
                    if (i + 1 < text.Length && text[i + 1] == '"')
                    {
                        field.Append('"');
                        i++;
                    }
                    else
                    {
                        inQuotes = false;
                    }
                }
                else
                {
                    field.Append(c);
                }

                continue;
            }

            switch (c)
            {
                case '"':
                    inQuotes = true;
                    break;
                case '\r':
                    break;
                case '\n':
                    cells.Add(field.ToString());
                    field.Clear();
                    rows.Add(cells.ToArray());
                    cells.Clear();
                    break;
                default:
                    if (c == delimiter)
                    {
                        cells.Add(field.ToString());
                        field.Clear();
                    }
                    else
                    {
                        field.Append(c);
                    }

                    break;
            }
        }

        if (field.Length > 0 || cells.Count > 0)
        {
            cells.Add(field.ToString());
            rows.Add(cells.ToArray());
        }

        return rows;
    }
}
