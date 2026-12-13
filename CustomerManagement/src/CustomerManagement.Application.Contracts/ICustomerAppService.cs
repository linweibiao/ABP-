using CustomerManagement.Dtos;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace CustomerManagement.Application.Contracts;

// 应用服务接口：契约层定义接口，应用层实现，
// HttpApi 层的约定控制器扫描这个接口生成 HTTP API
public interface ICustomerAppService : IApplicationService
{
    Task<PagedResultDto<CustomerDto>> GetListAsync(GetCustomerListDto input);
    Task<CustomerDto> GetAsync(Guid id);
    Task<CustomerDto> CreateAsync(CreateUpdateCustomerDto input);
    Task<CustomerDto> UpdateAsync(Guid id, CreateUpdateCustomerDto input);
    Task DeleteAsync(Guid id);
    Task<ImportResultDto> ImportAsync(List<CreateUpdateCustomerDto> items);
}
