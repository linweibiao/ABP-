using System.ComponentModel.DataAnnotations;
using CustomerManagement.Domain.Shared;
using Volo.Abp.Application.Dtos;

namespace CustomerManagement.Dtos;

// 出参
public class CustomerDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string IdNumber { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Remark { get; set; } = string.Empty;
    public DateTime CreationTime { get; set; }
}

// 入参（新增/修改共用）：长度上限引用 Domain.Shared 里的常量
public class CreateUpdateCustomerDto
{
    [MaxLength(CustomerConsts.MaxNameLength)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(CustomerConsts.MaxIdNumberLength)]
    public string IdNumber { get; set; } = string.Empty;

    [MaxLength(CustomerConsts.MaxPhoneLength)]
    public string Phone { get; set; } = string.Empty;

    public string Remark { get; set; } = string.Empty;
}

// 分页查询参数：SkipCount / MaxResultCount 是 ABP 分页标准字段
public class GetCustomerListDto : PagedAndSortedResultRequestDto
{
    public string? Filter { get; set; }
}

// 批量导入结果：成功几条、失败几条、失败原因明细
public class ImportResultDto
{
    public int SuccessCount { get; set; }
    public List<ImportFailureDto> Failures { get; set; } = new();
}

public class ImportFailureDto
{
    public int Row { get; set; }
    public string Name { get; set; } = string.Empty;
    public string IdNumber { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
}
