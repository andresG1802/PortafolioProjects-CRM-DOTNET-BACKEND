using CRM.Api.Common;
using CRM.Api.Entities;
using CRM.Api.Repositories.Customers;
using CRM.Api.Requests.Customers;
using CRM.Api.Responses.Customers;

namespace CRM.Api.Services.Customers;

public class CustomerService(ICustomerRepository repository)
{
    public async Task<PagedResponse<CustomerResponse>> ListAsync(ListCustomersRequest req, CancellationToken ct)
    {
        var (items, total) = await repository.ListAsync(req.PageNumber, req.PageSize, req.Search, ct);

        return new PagedResponse<CustomerResponse>
        {
            Items = items.Select(c => c.ToResponse()),
            TotalCount = total,
            PageNumber = req.PageNumber,
            PageSize = req.PageSize
        };
    }

    public async Task<CustomerResponse?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        var customer = await repository.GetByIdAsync(id, ct);
        return customer?.ToResponse();
    }

    public async Task<CustomerResponse> CreateAsync(CreateCustomerRequest req, CancellationToken ct)
    {
        var now = DateTime.UtcNow;
        var customer = new Customer
        {
            Id = Guid.NewGuid(),
            Name = req.Name,
            Email = req.Email,
            Phone = req.Phone,
            Company = req.Company,
            Address = req.Address,
            CreatedAt = now,
            UpdatedAt = now
        };

        await repository.AddAsync(customer, ct);
        await repository.SaveChangesAsync(ct);

        return customer.ToResponse();
    }

    public async Task<CustomerResponse?> UpdateAsync(UpdateCustomerRequest req, CancellationToken ct)
    {
        var customer = await repository.GetByIdAsync(req.Id, ct);
        if (customer is null)
        {
            return null;
        }

        customer.Name = req.Name;
        customer.Email = req.Email;
        customer.Phone = req.Phone;
        customer.Company = req.Company;
        customer.Address = req.Address;
        customer.UpdatedAt = DateTime.UtcNow;

        await repository.SaveChangesAsync(ct);

        return customer.ToResponse();
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken ct)
    {
        var customer = await repository.GetByIdAsync(id, ct);
        if (customer is null)
        {
            return false;
        }

        repository.Remove(customer);
        await repository.SaveChangesAsync(ct);

        return true;
    }
}
