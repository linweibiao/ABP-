using CustomerManagement.Application.Contracts;
using CustomerManagement.Domain;
using Volo.Abp.Application;
using Volo.Abp.Modularity;

namespace CustomerManagement.Application;

[DependsOn(
    typeof(CustomerManagementDomainModule),
    typeof(CustomerManagementApplicationContractsModule),
    typeof(AbpDddApplicationModule)
)]
public class CustomerManagementApplicationModule : AbpModule
{
}
