using System.IO.Compression;
using System.Text;
using System.Xml.Linq;

namespace CustomerManagement.Application.Importing;

// Word 解析器：.docx 同样是 zip 包，解压 word/document.xml，
// 按段落收集文本（表格单元格里的内容也会按段落读出来），
// 交给 CustomerParser 的「文本行」逻辑识别「姓名 + 身份证」。
public class WordImportParser : IImportParser
{
    private readonly CustomerParser _parser;

    public WordImportParser(CustomerParser parser)
    {
        _parser = parser;
    }

    public string Name => "Word（表格）";
    public string[] Extensions => new[] { ".docx", ".doc" };

    public ImportParseResult Parse(Stream stream, string fileName)
    {
        var ext = Path.GetExtension(fileName).ToLowerInvariant();
        var result = new ImportParseResult();

        if (ext == ".doc")
        {
            result.Problems.Add(new ImportProblem
            {
                Line = 1,
                Reason = "不支持老版 .doc，请先在 Word 中「另存为」.docx 再导入"
            });
            return result;
        }

        var lines = ReadDocx(stream);
        return _parser.ParseLines(lines, Name);
    }

    private static List<string> ReadDocx(Stream stream)
    {
        using var zip = new ZipArchive(stream, ZipArchiveMode.Read, leaveOpen: true);
        var entry = zip.GetEntry("word/document.xml")
                    ?? throw new InvalidDataException("不是有效的 .docx 文件，未找到正文内容。");

        using var entryStream = entry.Open();
        var doc = XDocument.Load(entryStream);
        XNamespace w = "http://schemas.openxmlformats.org/wordprocessingml/2006/main";
        var lines = new List<string>();

        foreach (var paragraph in doc.Descendants(w + "p"))
        {
            var sb = new StringBuilder();
            foreach (var node in paragraph.Descendants())
            {
                if (node.Name == w + "t") sb.Append(node.Value);
                else if (node.Name == w + "tab") sb.Append('\t');
                else if (node.Name == w + "br" || node.Name == w + "cr") sb.Append('\n');
            }

            foreach (var line in sb.ToString().Split('\n'))
                lines.Add(line);
        }

        return lines;
    }
}
