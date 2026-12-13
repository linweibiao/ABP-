using CustomerManagement.Application;
using CustomerManagement.Application.Importing;
using CustomerManagement.Dtos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CustomerManagement.HttpApi;

// 文件上传不走 ABP 的约定控制器（约定控制器只认 JSON），
// 所以这里写一个普通的 ASP.NET Core Controller 接收 multipart 文件，
// 解析、入库还是交给 ABP 的服务（多态导入器 + 应用服务）。
[ApiController]
[Route("api/app/customer-file")]
public class ImportController : ControllerBase
{
    // ABP 的 DI 容器会把所有 IImportParser 实现都注入进来（IEnumerable 注入）
    private readonly IEnumerable<IImportParser> parsers;
    private readonly CustomerAppService appService;

    public ImportController(
        IEnumerable<IImportParser> parsers,
        CustomerAppService appService)
    {
        this.parsers = parsers;
        this.appService = appService;
    }

    [HttpPost("import")]
    [RequestSizeLimit(20 * 1024 * 1024)]
    public async Task<ImportResultDto> Import(IFormFile file)
    {
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        var parser = parsers.FirstOrDefault(p => p.Extensions.Contains(ext));

        if (parser == null)
        {
            return new ImportResultDto
            {
                Failures = new List<ImportFailureDto>
                {
                    new()
                    {
                        Row = 1,
                        Name = file.FileName,
                        Reason = $"不支持的文件类型 {ext}，只支持 .xlsx / .docx / .txt / .csv"
                    }
                }
            };
        }

        // 复制到可回退的内存流（解析 zip 需要 Seek）
        await using var memory = new MemoryStream();
        await file.OpenReadStream().CopyToAsync(memory);

        // 关键：流当前位置在末尾，StreamReader 从当前位置开始读会读到空串
        memory.Position = 0;

        // 1. 按格式解析出「行」
        var parsed = parser.Parse(memory, file.FileName);

        // 2. 解析阶段的问题（比如 .xls 不支持）直接进失败明细
        var result = new ImportResultDto();
        foreach (var problem in parsed.Problems)
        {
            result.Failures.Add(new ImportFailureDto
            {
                Row = problem.Line,
                Name = string.Empty,
                IdNumber = string.Empty,
                Reason = problem.Reason
            });
        }

        // 3. 行转成入参 DTO，交给应用服务批量入库（内部有身份证校验 + 事务）
        var items = parsed.Rows.Select(r => new CreateUpdateCustomerDto
        {
            Name = r.Name,
            IdNumber = r.IdNumber,
            Phone = string.Empty,
            Remark = r.Remark
        }).ToList();

        if (items.Count > 0)
        {
            var importResult = await appService.ImportAsync(items);
            result.SuccessCount += importResult.SuccessCount;
            result.Failures.AddRange(importResult.Failures);
        }

        return result;
    }
}
