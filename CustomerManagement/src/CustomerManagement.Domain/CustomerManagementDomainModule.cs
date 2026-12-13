using CustomerManagement.Domain.Shared;
using Volo.Abp.Domain;
using Volo.Abp.Modularity;

namespace CustomerManagement.Domain;

[DependsOn(
    typeof(CustomerManagementDomainSharedModule),
    typeof(AbpDddDomainModule)
)]
public class CustomerManagementDomainModule : AbpModule
{
}
