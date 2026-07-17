using CRM.Api.Entities;

namespace CRM.Api.Repositories.Notes;

public interface INoteRepository
{
    Task<Note?> GetByIdAsync(Guid id, CancellationToken ct);

    Task<(IReadOnlyList<Note> Items, int TotalCount)> ListAsync(
        int pageNumber, int pageSize, Guid? customerId, Guid? leadId, Guid? dealId, CancellationToken ct);

    Task AddAsync(Note note, CancellationToken ct);
    void Remove(Note note);
    Task SaveChangesAsync(CancellationToken ct);
}
