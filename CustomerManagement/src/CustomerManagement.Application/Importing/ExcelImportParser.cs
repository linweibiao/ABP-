using System.IO.Compression;
using System.Xml.Linq;

namespace CustomerManagement.Application.Importing;

// Excel 解析器：.xlsx 是 zip 包，直接解压读 XML（共享字符串 + 第一个工作表），
// 不依赖任何第三方库。.xls（老格式）服务端无法解析，提示另存为 .xlsx。
public class ExcelImportParser : IImportParser
{
    private const string SpreadsheetNs = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";

    private readonly CustomerParser _parser;

    public ExcelImportParser(CustomerParser parser)
    {
        _parser = parser;
    }

    public string Name => "Excel";
    public string[] Extensions => new[] { ".xlsx", ".xlsm", ".xls" };

    public ImportParseResult Parse(Stream stream, string fileName)
    {
        var ext = Path.GetExtension(fileName).ToLowerInvariant();
        var result = new ImportParseResult();

        if (ext == ".xls")
        {
            result.Problems.Add(new ImportProblem
            {
                Line = 1,
                Reason = "不支持老版 .xls，请先在 Excel 中「另存为」.xlsx 再导入"
            });
            return result;
        }

        var rows = ReadXlsx(stream);
        return _parser.ParseRows(rows, Name);
    }

    private static List<string[]> ReadXlsx(Stream stream)
    {
        using var zip = new ZipArchive(stream, ZipArchiveMode.Read, leaveOpen: true);
        var shared = ReadSharedStrings(zip);
        var sheetPath = ResolveFirstSheet(zip);
        var entry = zip.GetEntry(sheetPath) ?? throw new InvalidDataException("Excel 文件中没有可读取的工作表");

        using var entryStream = entry.Open();
        var doc = XDocument.Load(entryStream);
        XNamespace ns = SpreadsheetNs;
        var sheetData = doc.Root?.Element(ns + "sheetData");
        if (sheetData == null) return new List<string[]>();

        var rows = new List<string[]>();
        var autoRow = 0;

        foreach (var rowEl in sheetData.Elements(ns + "row"))
        {
            var rowIndex = int.TryParse((string?)rowEl.Attribute("r"), out var rn) ? rn : autoRow + 1;
            autoRow = rowIndex;

            var cells = new SortedDictionary<int, string>();
            var autoCol = 0;

            foreach (var cell in rowEl.Elements(ns + "c"))
            {
                var colIndex = autoCol + 1;
                var cellRef = (string?)cell.Attribute("r");
                if (!string.IsNullOrEmpty(cellRef)) colIndex = ColumnIndex(cellRef);
                autoCol = colIndex;

                var type = (string?)cell.Attribute("t") ?? "n";
                string value;

                if (type == "inlineStr")
                {
                    value = string.Concat(cell.Descendants(ns + "t").Select(t => t.Value));
                }
                else
                {
                    value = cell.Element(ns + "v")?.Value ?? string.Empty;
                    if (type == "s" && int.TryParse(value, out var idx) && idx >= 0 && idx < shared.Count)
                        value = shared[idx];
                }

                cells[colIndex] = value.Trim();
            }

            if (cells.Count == 0) continue;

            var max = cells.Keys.Max();
            var arr = new string[max];
            for (var i = 1; i <= max; i++)
                arr[i - 1] = cells.TryGetValue(i, out var v) ? v : string.Empty;

            rows.Add(arr);
        }

        return rows;
    }

    private static List<string> ReadSharedStrings(ZipArchive zip)
    {
        var entry = zip.GetEntry("xl/sharedStrings.xml");
        if (entry == null) return new List<string>();

        using var stream = entry.Open();
        var doc = XDocument.Load(stream);
        XNamespace ns = SpreadsheetNs;

        return doc.Root?
            .Elements(ns + "si")
            .Select(si => string.Concat(si.Descendants(ns + "t").Select(t => t.Value)))
            .ToList() ?? new List<string>();
    }

    private static string ResolveFirstSheet(ZipArchive zip)
    {
        try
        {
            var workbookEntry = zip.GetEntry("xl/workbook.xml");
            var relsEntry = zip.GetEntry("xl/_rels/workbook.xml.rels");
            if (workbookEntry != null && relsEntry != null)
            {
                XNamespace main = SpreadsheetNs;
                XNamespace rel = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";
                XNamespace pkg = "http://schemas.openxmlformats.org/package/2006/relationships";

                using var wbStream = workbookEntry.Open();
                var wb = XDocument.Load(wbStream);
                var firstSheet = wb.Root?.Element(main + "sheets")?.Elements(main + "sheet").FirstOrDefault();
                var rId = firstSheet?.Attribute(rel + "id")?.Value;

                if (!string.IsNullOrEmpty(rId))
                {
                    using var relStream = relsEntry.Open();
                    var rels = XDocument.Load(relStream);
                    var target = rels.Root?
                        .Elements(pkg + "Relationship")
                        .FirstOrDefault(x => (string?)x.Attribute("Id") == rId)?
                        .Attribute("Target")?.Value;

                    if (!string.IsNullOrEmpty(target))
                    {
                        target = target.Replace('\\', '/').TrimStart('/');
                        if (!target.StartsWith("xl/", StringComparison.OrdinalIgnoreCase))
                            target = "xl/" + target;

                        if (zip.GetEntry(target) != null) return target;
                    }
                }
            }
        }
        catch
        {
            // 结构没读出来时，按普通行再试一次
        }

        var fallback = zip.Entries
            .Where(e => e.FullName.StartsWith("xl/worksheets/sheet", StringComparison.OrdinalIgnoreCase)
                        && e.FullName.EndsWith(".xml", StringComparison.OrdinalIgnoreCase))
            .OrderBy(e => e.FullName)
            .FirstOrDefault();

        return fallback?.FullName ?? throw new InvalidDataException("Excel 文件中没有可读取的工作表");
    }

    private static int ColumnIndex(string cellRef)
    {
        var index = 0;
        var hasLetter = false;

        foreach (var ch in cellRef)
        {
            if (!char.IsLetter(ch)) break;
            hasLetter = true;
            index = index * 26 + (char.ToUpperInvariant(ch) - 'A' + 1);
        }

        return hasLetter ? index : 0;
    }
}
