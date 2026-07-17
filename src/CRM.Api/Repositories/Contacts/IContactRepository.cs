using CRM.Api.Entities;

namespace CRM.Api.Repositories.Contacts;

public interface IContactRepository
{
    Task<Contact?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<(IReadOnlyList<Contact> Items, int TotalCount)> ListAsync(int pageNumber, int pageSize, Guid? customerId, CancellationToken ct);
    Task AddAsync(Contact contact, CancellationToken ct);
    void Remove(Contact contact);
    Task SaveChangesAsync(CancellationToken ct);
}
