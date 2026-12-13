using CustomerManagement.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore.SqlServer;
using Volo.Abp.Modularity;

namespace CustomerManagement.EntityFrameworkCore;

[DependsOn(
    typeof(CustomerManagementDomainModule),
    typeof(AbpEntityFrameworkCoreSqlServerModule)
)]
public class CustomerManagementEntityFrameworkCoreModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        // 注册 DbContext，并为所有实体创建默认仓储
        context.Services.AddAbpDbContext<CustomerDbContext>(options =>
        {
            options.AddDefaultRepositories(includeAllEntities: true);
        });

        // 自定义仓储替换默认实现（后注册覆盖先注册）
        context.Services.AddTransient<IRepository<Customer, Guid>, CustomerRepository>();

        // 让 EF Core 使用 SQL Server（连接串从 appsettings.json 读取）
        Configure<AbpDbContextOptions>(options =>
        {
            options.Configure(ctx =>
            {
                ctx.DbContextOptions.UseSqlServer(
                    context.Services.GetConfiguration().GetConnectionString("Default"));
            });
        });
    }
}
