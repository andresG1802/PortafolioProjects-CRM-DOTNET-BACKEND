using CRM.Api.Entities;

namespace CRM.Api.Repositories.Deals;

public interface IDealRepository
{
    Task<Deal?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<(IReadOnlyList<Deal> Items, int TotalCount)> ListAsync(int pageNumber, int pageSize, Guid? customerId, CancellationToken ct);
    Task AddAsync(Deal deal, CancellationToken ct);
    void Remove(Deal deal);
    Task SaveChangesAsync(CancellationToken ct);
}
