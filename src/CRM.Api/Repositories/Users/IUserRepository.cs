using CRM.Api.Entities;

namespace CRM.Api.Repositories.Users;

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email, CancellationToken ct);
    Task<User?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<(IReadOnlyList<User> Items, int TotalCount)> ListAsync(int pageNumber, int pageSize, CancellationToken ct);
    Task AddAsync(User user, CancellationToken ct);
    void Remove(User user);
    Task SaveChangesAsync(CancellationToken ct);
}
