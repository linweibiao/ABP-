using Volo.Abp.Domain.Entities.Auditing;

namespace CustomerManagement.Domain;

// 客户实体：FullAuditedAggregateRoot 自带主键、创建/修改时间、软删除这些字段
public class Customer : FullAuditedAggregateRoot<Guid>
{
    public Customer()
    {
        Id = Guid.NewGuid(); // 主键这里自己 new，不用另外注册 IGuidGenerator
    }

    public string Name { get; set; } = string.Empty;
    public string IdNumber { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Remark { get; set; } = string.Empty;
}
