using CustomerManagement.Domain;
using CustomerManagement.Application.Contracts;
using CustomerManagement.Dtos;
using Microsoft.EntityFrameworkCore;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace CustomerManagement.Application;

// 实现契约层的 ICustomerAppService 接口，方法按约定自动变成 HTTP 接口
public class CustomerAppService : ApplicationService, ICustomerAppService
{
    // 仓储：增删改查都走它，不用直接碰 DbContext
    private readonly IRepository<Customer, Guid> repository;

    public CustomerAppService(IRepository<Customer, Guid> repository)
    {
        this.repository = repository;
    }

    public virtual async Task<PagedResultDto<CustomerDto>> GetListAsync(GetCustomerListDto input)
    {
        var query = await repository.GetQueryableAsync();

        // 关键字过滤：姓名 / 身份证 / 电话
        if (!string.IsNullOrWhiteSpace(input.Filter))
        {
            query = query.Where(x =>
                x.Name.Contains(input.Filter) ||
                x.IdNumber.Contains(input.Filter) ||
                x.Phone.Contains(input.Filter));
        }

        query = query.OrderByDescending(x => x.CreationTime);

        var totalCount = await query.CountAsync();
        var items = await query.Skip(input.SkipCount).Take(input.MaxResultCount).ToListAsync();

        return new PagedResultDto<CustomerDto>(
            totalCount,
            items.Select(ToDto).ToList());
    }

    public virtual async Task<CustomerDto> GetAsync(Guid id)
    {
        var customer = await repository.GetAsync(id);
        return ToDto(customer);
    }

    public virtual async Task<CustomerDto> CreateAsync(CreateUpdateCustomerDto input)
    {
        if (string.IsNullOrWhiteSpace(input.Name))
        {
            throw new UserFriendlyException("姓名不能为空");
        }

        if (!IdCardUtil.IsValid(input.IdNumber))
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

        await repository.InsertAsync(customer);
        return ToDto(customer);
    }

    public virtual async Task<CustomerDto> UpdateAsync(Guid id, CreateUpdateCustomerDto input)
    {
        var customer = await repository.GetAsync(id);

        if (!IdCardUtil.IsValid(input.IdNumber))
        {
            throw new UserFriendlyException("身份证号格式不正确");
        }

        customer.Name = input.Name;
        customer.IdNumber = input.IdNumber;
        customer.Phone = input.Phone;
        customer.Remark = input.Remark;

        await repository.UpdateAsync(customer);
        return ToDto(customer);
    }

    public virtual async Task DeleteAsync(Guid id)
    {
        await repository.DeleteAsync(id);
    }

    // 批量导入：逐条校验身份证，合法的入库，不合法的记进失败明细
    public virtual async Task<ImportResultDto> ImportAsync(List<CreateUpdateCustomerDto> items)
    {
        var result = new ImportResultDto();
        var i = 0;

        foreach (var item in items)
        {
            i++;

            if (string.IsNullOrWhiteSpace(item.Name) || item.Name == "（未识别）")
            {
                result.Failures.Add(new ImportFailureDto
                {
                    Row = i,
                    Name = item.Name,
                    IdNumber = item.IdNumber,
                    Reason = "姓名没有识别出来"
                });
                continue;
            }

            if (!IdCardUtil.IsValid(item.IdNumber))
            {
                result.Failures.Add(new ImportFailureDto
                {
                    Row = i,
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

            await repository.InsertAsync(customer);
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
