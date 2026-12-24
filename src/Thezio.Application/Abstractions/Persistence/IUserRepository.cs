using Thezio.Domain.Entities;

namespace Thezio.Application.Abstractions.Persistence;

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByEmailAsync(string email, CancellationToken ct = default);
    Task<bool> EmailExistsAsync(string email, int? excludeUserId = null, CancellationToken ct = default);
    Task<User?> GetWithProfileAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<User>> ListWithProfilesAsync(CancellationToken ct = default);
}
