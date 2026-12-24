using Microsoft.EntityFrameworkCore;
using Thezio.Application.Abstractions.Persistence;
using Thezio.Domain.Entities;

namespace Thezio.Infrastructure.Persistence.Repositories;

public class UserRepository : Repository<User>, IUserRepository
{
    public UserRepository(AppDbContext context) : base(context)
    {
    }

    public Task<User?> GetByEmailAsync(string email, CancellationToken ct = default) =>
        Set.FirstOrDefaultAsync(u => u.Email == email.ToLower(), ct);

    public Task<bool> EmailExistsAsync(string email, int? excludeUserId = null, CancellationToken ct = default) =>
        Set.AnyAsync(u => u.Email == email.ToLower() && (excludeUserId == null || u.Id != excludeUserId), ct);

    public Task<User?> GetWithProfileAsync(int id, CancellationToken ct = default) =>
        Set.Include(u => u.Student).Include(u => u.Professor).FirstOrDefaultAsync(u => u.Id == id, ct);

    public async Task<IReadOnlyList<User>> ListWithProfilesAsync(CancellationToken ct = default) =>
        await Set.AsNoTracking()
            .Include(u => u.Student)
            .Include(u => u.Professor)
            .OrderBy(u => u.Role).ThenBy(u => u.FullName)
            .ToListAsync(ct);
}
