using CustomerManagement.Domain;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.DependencyInjection;
using Volo.Abp.EntityFrameworkCore;

namespace CustomerManagement.EntityFrameworkCore;

// 项目自己的 DbContext：继承 AbpDbContext<T>
public class CustomerDbContext : AbpDbContext<CustomerDbContext>
{
    public DbSet<Customer> Customers => Set<Customer>();

    // 设计时/EF 工具用：dotnet ef 迁移走这个构造
    public CustomerDbContext(DbContextOptions<CustomerDbContext> options)
        : base(options)
    {
    }

    // 运行时用：DI 会优先选参数多的构造，顺便把 LazyServiceProvider 填上，
    // 这样 AbpDbContext 内部的 UnitOfWorkManager、DataFilter 等才能用
    public CustomerDbContext(
        DbContextOptions<CustomerDbContext> options,
        IAbpLazyServiceProvider lazyServiceProvider)
        : base(options)
    {
        LazyServiceProvider = lazyServiceProvider;
    }
}
