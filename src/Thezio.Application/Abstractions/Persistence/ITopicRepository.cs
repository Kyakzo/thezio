using Thezio.Domain.Entities;

namespace Thezio.Application.Abstractions.Persistence;

public interface ITopicRepository : IRepository<Topic>
{
    Task<IReadOnlyList<Topic>> SearchAsync(string? searchTerm, string? department, bool onlyOpen, CancellationToken ct = default);
    Task<Topic?> GetDetailsAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<Topic>> ListByProfessorAsync(int professorId, CancellationToken ct = default);
    Task<IReadOnlyList<string>> ListDepartmentsAsync(CancellationToken ct = default);
}
