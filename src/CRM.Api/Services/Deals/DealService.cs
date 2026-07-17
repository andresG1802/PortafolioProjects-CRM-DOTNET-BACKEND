using CRM.Api.Common;
using CRM.Api.Entities;
using CRM.Api.Repositories.Customers;
using CRM.Api.Repositories.Deals;
using CRM.Api.Requests.Deals;
using CRM.Api.Responses.Deals;

namespace CRM.Api.Services.Deals;

public class DealService(IDealRepository repository, ICustomerRepository customerRepository)
{
    public async Task<PagedResponse<DealResponse>> ListAsync(ListDealsRequest req, CancellationToken ct)
    {
        var (items, total) = await repository.ListAsync(req.PageNumber, req.PageSize, req.CustomerId, ct);

        return new PagedResponse<DealResponse>
        {
            Items = items.Select(d => d.ToResponse()),
            TotalCount = total,
            PageNumber = req.PageNumber,
            PageSize = req.PageSize
        };
    }

    public async Task<DealResponse?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        var deal = await repository.GetByIdAsync(id, ct);
        return deal?.ToResponse();
    }

    public async Task<DealResponse?> CreateAsync(CreateDealRequest req, CancellationToken ct)
    {
        var customerExists = await customerRepository.ExistsAsync(req.CustomerId, ct);
        if (!customerExists)
        {
            return null;
        }

        var deal = new Deal
        {
            Id = Guid.NewGuid(),
            Title = req.Title,
            CustomerId = req.CustomerId,
            Value = req.Value,
            ExpectedCloseDate = req.ExpectedCloseDate,
            AssignedToUserId = req.AssignedToUserId,
            CreatedAt = DateTime.UtcNow
        };

        await repository.AddAsync(deal, ct);
        await repository.SaveChangesAsync(ct);

        return deal.ToResponse();
    }

    public async Task<DealResponse?> UpdateAsync(UpdateDealRequest req, CancellationToken ct)
    {
        var deal = await repository.GetByIdAsync(req.Id, ct);
        if (deal is null)
        {
            return null;
        }

        deal.Title = req.Title;
        deal.Value = req.Value;
        deal.Stage = req.Stage;
        deal.ExpectedCloseDate = req.ExpectedCloseDate;
        deal.AssignedToUserId = req.AssignedToUserId;

        await repository.SaveChangesAsync(ct);

        return deal.ToResponse();
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken ct)
    {
        var deal = await repository.GetByIdAsync(id, ct);
        if (deal is null)
        {
            return false;
        }

        repository.Remove(deal);
        await repository.SaveChangesAsync(ct);

        return true;
    }
}
