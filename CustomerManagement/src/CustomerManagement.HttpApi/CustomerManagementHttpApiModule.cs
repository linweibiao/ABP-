using CustomerManagement.Application;
using CustomerManagement.Application.Contracts;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.Modularity;

namespace CustomerManagement.HttpApi;

[DependsOn(
    typeof(CustomerManagementApplicationContractsModule),
    typeof(AbpAspNetCoreMvcModule)
)]
public class CustomerManagementHttpApiModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        // 把 Application 程序集里的应用服务（实现类）生成成控制器，
        // 服务接口定义在 Contracts 层（官方模板同款姿势）
        // （不写这句话接口全 404）
        Configure<AbpAspNetCoreMvcOptions>(options =>
        {
            options.ConventionalControllers.Create(typeof(CustomerManagementApplicationModule).Assembly);
        });
    }
}
