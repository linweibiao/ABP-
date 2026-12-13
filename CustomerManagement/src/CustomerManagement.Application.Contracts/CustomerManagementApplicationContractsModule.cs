using CustomerManagement.Domain.Shared;
using Volo.Abp.Modularity;

namespace CustomerManagement.Application.Contracts;

[DependsOn(
    typeof(CustomerManagementDomainSharedModule)
)]
public class CustomerManagementApplicationContractsModule : AbpModule
{
}
