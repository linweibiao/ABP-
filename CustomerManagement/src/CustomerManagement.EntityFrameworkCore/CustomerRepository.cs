using CustomerManagement.Domain;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace CustomerManagement.EntityFrameworkCore;

// 自定义仓储：继承 EfCoreRepository，把基类依赖的属性注入改成构造注入
public class CustomerRepository :
    EfCoreRepository<CustomerDbContext, Customer, Guid>,
    IRepository<Customer, Guid>
{
    public CustomerRepository(
        IDbContextProvider<CustomerDbContext> dbContextProvider,
        IAbpLazyServiceProvider lazyServiceProvider,
        IServiceProvider serviceProvider)
        : base(dbContextProvider)
    {
        LazyServiceProvider = lazyServiceProvider;
        ServiceProvider = serviceProvider;
    }
}
