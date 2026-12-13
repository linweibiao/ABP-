using CustomerManagement.Domain;
using CustomerManagement.Application.Contracts;
using CustomerManagement.Dtos;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Linq;

namespace CustomerManagement.Application;

// 实现契约层定义的接口；方法按约定自动暴露成 HTTP 接口（不用写 Controller）
public class CustomerAppService : ApplicationService, ICustomerAppService
{
    // 仓储：数据访问统一走它，不直接碰 DbContext 和 SQL
    private readonly IRepository<Customer, Guid> _repository;
    private readonly IIdCardValidator _idCardValidator;

    // ABP 的异步查询执行器抽象：接口在框架核心，实现在 EF 层注册，
    // 应用层不依赖任何 EF 类型也能做异步查询（构造注入，避开属性注入）
    private readonly IAsyncQueryableExecuter _asyncExecuter;

    public CustomerAppService(
        IRepository<Customer, Guid> repository,
        IIdCardValidator idCardValidator,
        IAsyncQueryableExecuter asyncExecuter)
    {
        _repository = repository;
        _idCardValidator = idCardValidator;
        _asyncExecuter = asyncExecuter;
    }

    public virtual async Task<PagedResultDto<CustomerDto>> GetListAsync(GetCustomerListDto input)
    {
        var query = await _repository.GetQueryableAsync();

        // 关键字过滤：姓名 / 身份证 / 电话
        if (!string.IsNullOrWhiteSpace(input.Filter))
        {
            query = query.Where(x =>
                x.Name.Contains(input.Filter) ||
                x.IdNumber.Contains(input.Filter) ||
                x.Phone.Contains(input.Filter));
        }

        query = query.OrderByDescending(x => x.CreationTime);

        var totalCount = await _asyncExecuter.CountAsync(query);
        var items = await _asyncExecuter.ToListAsync(
            query.Skip(input.SkipCount).Take(input.MaxResultCount));

        return new PagedResultDto<CustomerDto>(
            totalCount,
            items.Select(ToDto).ToList());
    }

    public virtual async Task<CustomerDto> GetAsync(Guid id)
    {
        var customer = await _repository.GetAsync(id);
        return ToDto(customer);
    }

    public virtual async Task<CustomerDto> CreateAsync(CreateUpdateCustomerDto input)
    {
        if (string.IsNullOrWhiteSpace(input.Name))
        {
            throw new UserFriendlyException("姓名不能为空");
        }

        if (!_idCardValidator.IsValid(input.IdNumber))
        {
            throw new UserFriendlyException("身份证号格式不正确");
        }

        var customer = new Customer
        {
            Name = input.Name,
            IdNumber = input.IdNumber,
            Phone = input.Phone,
            Remark = input.Remark
        };

        // 插入走仓储；配合工作单元，请求结束时统一提交事务
        await _repository.InsertAsync(customer);
        return ToDto(customer);
    }

    public virtual async Task<CustomerDto> UpdateAsync(Guid id, CreateUpdateCustomerDto input)
    {
        var customer = await _repository.GetAsync(id);

        if (!_idCardValidator.IsValid(input.IdNumber))
        {
            throw new UserFriendlyException("身份证号格式不正确");
        }

        customer.Name = input.Name;
        customer.IdNumber = input.IdNumber;
        customer.Phone = input.Phone;
        customer.Remark = input.Remark;

        await _repository.UpdateAsync(customer);
        return ToDto(customer);
    }

    public virtual async Task DeleteAsync(Guid id)
    {
        await _repository.DeleteAsync(id);
    }

    // 批量导入：逐条校验身份证，合法的入库，不合法的记进失败明细。
    // 整个方法在一个工作单元里，最后统一提交事务。
    public virtual async Task<ImportResultDto> ImportAsync(List<CreateUpdateCustomerDto> items)
    {
        var result = new ImportResultDto();
        var rowNo = 0;

        foreach (var item in items)
        {
            rowNo++;

            if (string.IsNullOrWhiteSpace(item.Name) || item.Name == "（未识别）")
            {
                result.Failures.Add(new ImportFailureDto
                {
                    Row = rowNo,
                    Name = item.Name,
                    IdNumber = item.IdNumber,
                    Reason = "姓名没有识别出来"
                });
                continue;
            }

            if (!_idCardValidator.IsValid(item.IdNumber))
            {
                result.Failures.Add(new ImportFailureDto
                {
                    Row = rowNo,
                    Name = item.Name,
                    IdNumber = item.IdNumber,
                    Reason = "身份证号格式不正确"
                });
                continue;
            }

            var customer = new Customer
            {
                Name = item.Name,
                IdNumber = item.IdNumber,
                Phone = item.Phone,
                Remark = item.Remark
            };

            await _repository.InsertAsync(customer);
            result.SuccessCount++;
        }

        return result;
    }

    private static CustomerDto ToDto(Customer customer)
    {
        return new CustomerDto
        {
            Id = customer.Id,
            Name = customer.Name,
            IdNumber = customer.IdNumber,
            Phone = customer.Phone,
            Remark = customer.Remark,
            CreationTime = customer.CreationTime
        };
    }
}
