using System.Text;
using System.Text.RegularExpressions;
using Volo.Abp.DependencyInjection;

namespace CustomerManagement.Application.Importing;

// 核心解析器：把「表格行」或「文本行」里散落的姓名、身份证号提取出来。
// 两种模式：表格找表头定位列；文本用身份证正则反向找姓名。
public class CustomerParser : ITransientDependency
{
    private static readonly Regex IdRegex = new(@"(?<!\d)(\d{17}[\dX]|\d{15})(?!\d)", RegexOptions.Compiled);
    private static readonly Regex NameLabelRegex = new(@"(?:客户姓名|客户名称|姓\s*名|名\s*字)\s*[:：]?\s*([\u4e00-\u9fa5·]{2,20})", RegexOptions.Compiled);
    private static readonly Regex SpacesBetweenDigitsRegex = new(@"(?<=\d)[ \t\u00A0]+(?=\d)", RegexOptions.Compiled);

    private static readonly Regex LabelWordsRegex = new(
        @"(客户姓名|客户名称|身份证件号码|身份证件号|身份证号码|身份证号|证件号码|证件号|姓名|名字|序号|编号|性别|民族|出生日期|出生年月|出生|年龄|住址|地址|联系电话|电话|手机号码|手机号|手机|备注|客户|名单)",
        RegexOptions.Compiled);

    private static readonly string[] NameHeaders = { "客户姓名", "客户名称", "姓名", "名字", "联系人", "名称" };
    private static readonly string[] IdHeaders = { "身份证号码", "身份证号", "身份证件号码", "身份证件号", "身份证", "证件号码", "证件号", "证件编号" };
    private static readonly string[] NameNoise = { "名单", "客户", "信息", "以下", "如下", "合计", "备注", "序号", "表格", "数据", "统计", "说明" };

    private static readonly HashSet<string> StopWords = new(StringComparer.Ordinal)
    {
        "姓名", "名字", "客户", "客户姓名", "客户名称", "名单", "客户名单", "客户列表", "客户信息", "通讯录", "花名册",
        "序号", "编号", "性别", "男", "女", "民族", "出生", "出生日期", "年龄", "住址", "地址", "电话", "手机", "手机号",
        "联系电话", "身份证", "身份证号", "身份证号码", "证件号", "证件号码", "备注", "签发机关", "有效期限", "数据", "统计", "合计", "小计"
    };

    // 文本流解析（TXT、Word 段落）：按行找「姓名 + 身份证号」
    public ImportParseResult ParseLines(IReadOnlyList<string> lines, string source)
    {
        var result = new ImportParseResult();
        string? pendingName = null;
        var pendingAge = 0;
        var lineNo = 0;

        foreach (var rawLine in lines)
        {
            lineNo++;
            var raw = rawLine ?? string.Empty;
            var line = NormalizeWidth(raw).Trim();
            if (line.Length == 0) continue;

            line = SpacesBetweenDigitsRegex.Replace(line, string.Empty);
            var labelName = ExtractLabelName(line);
            var matches = IdRegex.Matches(line);

            if (matches.Count == 0)
            {
                if (labelName != null)
                {
                    pendingName = labelName;
                    pendingAge = 0;
                }
                else if (TryStandaloneName(line, out var standalone))
                {
                    pendingName = standalone;
                    pendingAge = 0;
                }
                else if (pendingName != null && ++pendingAge > 4)
                {
                    pendingName = null;
                }

                continue;
            }

            var searchStart = 0;
            var first = true;

            foreach (Match m in matches)
            {
                var id = m.Value.ToUpperInvariant();
                var segment = line.Substring(searchStart, m.Index - searchStart);
                searchStart = m.Index + m.Length;

                var name = ExtractNameFromText(segment);
                if (name.Length == 0 && first)
                    name = labelName ?? pendingName ?? string.Empty;
                else if (name.Length == 0)
                    name = pendingName ?? labelName ?? string.Empty;

                // 身份证号在前、姓名在后，例如「110101199003071234 张三」
                if (matches.Count == 1 && name.Length == 0 && searchStart < line.Length)
                {
                    var suffixName = ExtractNameFromText(line[searchStart..]);
                    if (suffixName.Length > 0) name = suffixName;
                }

                AddRow(result, name, id, source, lineNo, raw);
                first = false;
            }

            pendingName = null;
            pendingAge = 0;
        }

        return result;
    }

    // 表格解析（Excel、CSV）：先找表头定位「姓名列 / 身份证列」，再逐行取值
    public ImportParseResult ParseRows(IReadOnlyList<string[]> rows, string source)
    {
        var result = new ImportParseResult();
        if (rows.Count == 0) return result;

        var headerIndex = -1;
        var nameCol = -1;
        var idCol = -1;
        var scanCount = Math.Min(rows.Count, 10);

        for (var i = 0; i < scanCount; i++)
        {
            var n = FindHeaderColumn(rows[i], NameHeaders);
            var d = FindHeaderColumn(rows[i], IdHeaders);
            if (d >= 0)
            {
                headerIndex = i;
                nameCol = n;
                idCol = d;
                break;
            }
        }

        var start = headerIndex >= 0 ? headerIndex + 1 : 0;

        for (var r = start; r < rows.Count; r++)
        {
            var row = rows[r] ?? Array.Empty<string>();
            if (row.All(string.IsNullOrWhiteSpace)) continue;

            var idIdx = idCol;
            if (idIdx < 0 || idIdx >= row.Length || NormalizeWidth(row[idIdx]).Length == 0)
                idIdx = FindIdColumn(row);

            var idRaw = idIdx >= 0 && idIdx < row.Length ? row[idIdx] : string.Empty;
            var id = NormalizeWidth(idRaw).ToUpperInvariant();
            var name = nameCol >= 0 && nameCol < row.Length ? row[nameCol].Trim() : string.Empty;

            if (id.Length == 0)
            {
                if (LooksLikeBrokenId(idRaw))
                {
                    result.Problems.Add(new ImportProblem
                    {
                        Line = r + 1,
                        Reason = "身份证号被 Excel 当作数字保存，末位精度已丢失；请把该列设为「文本」后重新导入",
                        Raw = JoinRow(row)
                    });
                }

                continue;
            }

            if (name.Length == 0) name = GuessName(row, idIdx);
            AddRow(result, name, id, source, r + 1, JoinRow(row));
        }

        return result;
    }

    private static void AddRow(ImportParseResult result, string name, string id, string source, int lineNo, string raw)
    {
        result.Rows.Add(new CustomerImportRow
        {
            Name = string.IsNullOrWhiteSpace(name) ? "（未识别）" : name.Trim(),
            IdNumber = id
        });
    }

    private static string NormalizeWidth(string s)
    {
        if (string.IsNullOrEmpty(s)) return string.Empty;
        var sb = new StringBuilder(s.Length);
        foreach (var ch in s)
        {
            var c = ch;
            if (c >= '０' && c <= '９') c = (char)('0' + (c - '０'));
            else if (c >= 'Ａ' && c <= 'Ｚ') c = (char)('A' + (c - 'Ａ'));
            else if (c >= 'ａ' && c <= 'ｚ') c = (char)('a' + (c - 'ａ'));
            else if (c == '　') c = ' ';
            else if (c == '：') c = ':';
            else if (c == '，') c = ',';
            else if (c == '；') c = ';';
            else if (char.IsControl(c)) c = ' '; // Word 表格里的 \a 控制符
            sb.Append(c);
        }

        return sb.ToString();
    }

    private static string? ExtractLabelName(string line)
    {
        var m = NameLabelRegex.Match(line);
        if (!m.Success) return null;

        var name = m.Groups[1].Value.Trim('·');
        if (name.Length == 0 || StopWords.Contains(name)) return null;
        if (NameNoise.Any(name.Contains)) return null;
        return name;
    }

    private static bool TryStandaloneName(string line, out string name)
    {
        name = string.Empty;
        var text = line.Trim(' ', '\t', ':', '-', '_', '·', '"', '\'', '“', '”');
        if (text.Length is < 2 or > 4) return false;
        if (!Regex.IsMatch(text, @"^[\u4e00-\u9fa5]+$")) return false;
        if (StopWords.Contains(text)) return false;
        if (text.EndsWith('表') || text.EndsWith('单') || text.EndsWith('册')) return false;
        if (NameNoise.Any(text.Contains)) return false;

        name = text;
        return true;
    }

    private static string ExtractNameFromText(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return string.Empty;

        var t = LabelWordsRegex.Replace(text, " ");
        t = Regex.Replace(t, @"\d+", " ");
        t = t.Replace(':', ' ').Replace(',', ' ').Replace(';', ' ');
        t = t.Replace('：', ' ').Replace('，', ' ').Replace('；', ' ');

        var tokens = t.Split(
            new[] { ' ', '\t', '、', '|', '/', '\\', '(', ')', '（', '）', '[', ']', '【', '】', '<', '>', '《', '》', '"', '\'', '“', '”' },
            StringSplitOptions.RemoveEmptyEntries);

        foreach (var token in tokens)
        {
            var candidate = token.Trim('·', '.', '-', '_');
            if (candidate.Length is < 2 or > 15) continue;
            if (!Regex.IsMatch(candidate, @"^[\u4e00-\u9fa5·]+$")) continue;
            if (StopWords.Contains(candidate)) continue;
            if (NameNoise.Any(candidate.Contains)) continue;
            return candidate;
        }

        return string.Empty;
    }

    private static int FindHeaderColumn(string[] row, string[] headers)
    {
        if (row == null) return -1;

        for (var i = 0; i < row.Length; i++)
        {
            var cell = NormalizeWidth(row[i] ?? string.Empty).Replace(" ", string.Empty).Trim(':', '\t');
            if (cell.Length is 0 or > 12) continue;

            foreach (var header in headers)
                if (cell.Contains(header, StringComparison.Ordinal))
                    return i;
        }

        return -1;
    }

    private static int FindIdColumn(string[] row)
    {
        for (var i = 0; i < row.Length; i++)
        {
            var v = NormalizeWidth(row[i]);
            if (IdRegex.IsMatch(v) && IdRegex.Match(v).Value == v.Trim())
                return i;
        }

        for (var i = 0; i < row.Length; i++)
        {
            if (IdRegex.IsMatch(NormalizeWidth(row[i]))) return i;
        }

        return -1;
    }

    private static string GuessName(string[] row, int idIdx)
    {
        if (idIdx > 0)
        {
            for (var i = idIdx - 1; i >= 0; i--)
            {
                var n = ExtractNameFromText(row[i]);
                if (n.Length > 0) return n;
            }
        }

        for (var i = idIdx + 1; i < row.Length; i++)
        {
            var n = ExtractNameFromText(row[i]);
            if (n.Length > 0) return n;
        }

        for (var i = 0; i < row.Length; i++)
        {
            if (i == idIdx) continue;
            var n = ExtractNameFromText(row[i]);
            if (n.Length > 0) return n;
        }

        return string.Empty;
    }

    private static bool LooksLikeBrokenId(string raw)
    {
        var s = NormalizeWidth(raw);
        if (s.Length == 0) return false;
        if (s.Contains('E') && s.Any(char.IsDigit)) return true;

        var digits = s.Count(char.IsDigit);
        return digits >= 15 || (digits >= 12 && s.Length <= 20);
    }

    private static string JoinRow(string[] row)
    {
        var text = string.Join(" | ", row.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.Trim()));
        return text.Length > 200 ? text[..200] + "…" : text;
    }
}
