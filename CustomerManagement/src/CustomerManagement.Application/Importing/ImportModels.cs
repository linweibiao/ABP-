namespace CustomerManagement.Application.Importing;

// 解析出来的一条客户数据（导入阶段不做校验，校验交给应用服务统一做）
public class CustomerImportRow
{
    public string Name { get; set; } = string.Empty;
    public string IdNumber { get; set; } = string.Empty;
    public string Remark { get; set; } = string.Empty;
}

// 解析阶段发现的问题（比如 .xls 不支持、身份证疑似被 Excel 吞了精度）
public class ImportProblem
{
    public int Line { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string Raw { get; set; } = string.Empty;
}

// 一个文件解析完的结果：能入库的行 + 解析阶段的问题
public class ImportParseResult
{
    public List<CustomerImportRow> Rows { get; } = new();
    public List<ImportProblem> Problems { get; } = new();
}
