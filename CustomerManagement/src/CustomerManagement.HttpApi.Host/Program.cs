using Volo.Abp;
using Volo.Abp.Autofac;

var builder = WebApplication.CreateBuilder(args);

// 手工挂载 ABP：UseAutofac() 让 ABP 用 Autofac 做依赖注入容器（官方模板标配）
builder.Services.AddApplication<CustomerManagement.AppModule>(options =>
{
    options.UseAutofac();
});

var app = builder.Build();

// ABP 初始化：触发各模块的启动钩子
await app.InitializeApplicationAsync();

app.MapControllers();

await app.RunAsync();
