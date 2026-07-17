using CRM.Api.Database;
using CRM.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace CRM.Api.Repositories.Users;

public class UserRepository(AppDbContext db) : IUserRepository
{
    public Task<User?> GetByEmailAsync(string email, CancellationToken ct) =>
        db.Users.FirstOrDefaultAsync(u => u.Email == email, ct);

    public Task<User?> GetByIdAsync(Guid id, CancellationToken ct) =>
        db.Users.FirstOrDefaultAsync(u => u.Id == id, ct);

    public async Task<(IReadOnlyList<User> Items, int TotalCount)> ListAsync(int pageNumber, int pageSize, CancellationToken ct)
    {
        var query = db.Users.AsNoTracking().OrderBy(u => u.FullName).AsQueryable();

        var total = await query.CountAsync(ct);
        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return (items, total);
    }

    public async Task AddAsync(User user, CancellationToken ct) =>
        await db.Users.AddAsync(user, ct);

    public void Remove(User user) =>
        db.Users.Remove(user);

    public Task SaveChangesAsync(CancellationToken ct) =>
        db.SaveChangesAsync(ct);
}
