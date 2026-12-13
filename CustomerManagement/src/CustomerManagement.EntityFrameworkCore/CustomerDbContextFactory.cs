using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace CustomerManagement.EntityFrameworkCore;

// 只有 dotnet ef 命令行工具生成迁移时才用（应用运行时不走这里）
public class CustomerDbContextFactory : IDesignTimeDbContextFactory<CustomerDbContext>
{
    public CustomerDbContext CreateDbContext(string[] args)
    {
        // 从 Host 项目的 appsettings.json 读连接串，避免设计时和运行时写两遍
        var configuration = BuildConfiguration();

        var builder = new DbContextOptionsBuilder<CustomerDbContext>();
        builder.UseSqlServer(configuration.GetConnectionString("Default"));
        return new CustomerDbContext(builder.Options);
    }

    private static IConfigurationRoot BuildConfiguration()
    {
        return new ConfigurationBuilder()
            .SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "../CustomerManagement.HttpApi.Host/"))
            .AddJsonFile("appsettings.json", optional: false)
            .Build();
    }
}
