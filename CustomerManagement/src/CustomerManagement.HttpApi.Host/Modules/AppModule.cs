using CustomerManagement.Application;
using CustomerManagement.Application.Contracts;
using CustomerManagement.Domain;
using CustomerManagement.EntityFrameworkCore;
using CustomerManagement.HttpApi;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.OpenApi.Models;
using Volo.Abp;
using Volo.Abp.Autofac;
using Volo.Abp.Guids;
using Volo.Abp.Modularity;
using Volo.Abp.Swashbuckle;

namespace CustomerManagement;

// 宿主模块：把所有分层模块拼起来，再挂上 Autofac 和 Swagger
[DependsOn(
    typeof(CustomerManagementDomainModule),
    typeof(CustomerManagementApplicationContractsModule),
    typeof(CustomerManagementApplicationModule),
    typeof(CustomerManagementEntityFrameworkCoreModule),
    typeof(CustomerManagementHttpApiModule),
    typeof(AbpAutofacModule),
    typeof(AbpSwashbuckleModule)
)]
public class AppModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        // Guid 主键生成器：EF 仓储插入实体时用它生成主键，手搭时必须显式注册
        context.Services.TryAddTransient<IGuidGenerator, SequentialGuidGenerator>();

        // 接口文档：Swagger（不写 DocInclusionPredicate 的话文档里一个接口都没有）
        context.Services.AddAbpSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo { Title = "客户管理 API", Version = "v1" });
            options.DocInclusionPredicate((docName, description) => true);
            options.CustomSchemaIds(type => type.FullName);
        });
    }

    public override void OnApplicationInitialization(ApplicationInitializationContext context)
    {
        var app = context.GetApplicationBuilder();
        app.UseRouting();
        app.UseSwagger();
        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint("/swagger/v1/swagger.json", "CustomerManagement API");
        });
    }
}
