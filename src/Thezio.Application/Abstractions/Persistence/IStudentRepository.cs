using Thezio.Domain.Entities;

namespace Thezio.Application.Abstractions.Persistence;

public interface IStudentRepository : IReadRepository<Student>
{
    Task<Student?> GetByUserIdAsync(int userId, CancellationToken ct = default);
    Task<bool> StudentNumberExistsAsync(string studentNumber, int? excludeStudentId = null, CancellationToken ct = default);
}
