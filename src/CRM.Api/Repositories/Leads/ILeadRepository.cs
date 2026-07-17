using CRM.Api.Entities;
using CRM.Api.Entities.Enums;

namespace CRM.Api.Repositories.Leads;

public interface ILeadRepository
{
    Task<Lead?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<(IReadOnlyList<Lead> Items, int TotalCount)> ListAsync(int pageNumber, int pageSize, LeadStatus? status, CancellationToken ct);
    Task AddAsync(Lead lead, CancellationToken ct);
    void Remove(Lead lead);
    Task SaveChangesAsync(CancellationToken ct);
}
