using Thezio.Domain.Entities;

namespace Thezio.Application.Abstractions.Persistence;

public interface IProfessorRepository : IReadRepository<Professor>
{
    Task<Professor?> GetByUserIdAsync(int userId, CancellationToken ct = default);
}
