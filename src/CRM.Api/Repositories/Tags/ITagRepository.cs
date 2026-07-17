using CRM.Api.Entities;

namespace CRM.Api.Repositories.Tags;

public interface ITagRepository
{
    Task<Tag?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<IReadOnlyList<Tag>> ListAsync(CancellationToken ct);
    Task<bool> ExistsByNameAsync(string name, CancellationToken ct);
    Task AddAsync(Tag tag, CancellationToken ct);
    void Remove(Tag tag);

    Task<IReadOnlyList<Tag>> ListByCustomerAsync(Guid customerId, CancellationToken ct);
    Task<bool> IsAssignedAsync(Guid customerId, Guid tagId, CancellationToken ct);
    Task AssignToCustomerAsync(Guid customerId, Guid tagId, CancellationToken ct);
    Task<bool> RemoveFromCustomerAsync(Guid customerId, Guid tagId, CancellationToken ct);

    Task SaveChangesAsync(CancellationToken ct);
}
