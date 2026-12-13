using CustomerManagement.Domain;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace CustomerManagement.EntityFrameworkCore;

// 自定义仓储：继承 EfCoreRepository，手动把 LazyServiceProvider、ServiceProvider
// 在构造里塞进去，不然属性注入是空的，一插入实体就空引用（见文档坑 2）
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
