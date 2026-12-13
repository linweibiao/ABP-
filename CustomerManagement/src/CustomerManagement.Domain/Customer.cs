using Volo.Abp.Domain.Entities.Auditing;

namespace CustomerManagement.Domain;

// 客户聚合根：自动带上 Id、创建时间、修改时间、软删除、乐观锁等审计字段
public class Customer : FullAuditedAggregateRoot<Guid>
{
    public string Name { get; set; } = string.Empty;      // 姓名
    public string IdNumber { get; set; } = string.Empty;  // 身份证号
    public string Phone { get; set; } = string.Empty;     // 电话
    public string Remark { get; set; } = string.Empty;    // 备注
}
