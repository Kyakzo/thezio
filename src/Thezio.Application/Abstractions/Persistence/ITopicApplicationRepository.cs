using Thezio.Domain.Entities;

namespace Thezio.Application.Abstractions.Persistence;

public interface ITopicApplicationRepository : IRepository<TopicApplication>
{
    Task<IReadOnlyList<TopicApplication>> ListByStudentAsync(int studentId, CancellationToken ct = default);
    Task<IReadOnlyList<TopicApplication>> ListByProfessorAsync(int professorId, CancellationToken ct = default);
    Task<IReadOnlyList<TopicApplication>> ListAllWithDetailsAsync(CancellationToken ct = default);
    Task<TopicApplication?> GetWithDetailsAsync(int id, CancellationToken ct = default);
    Task<bool> ExistsAsync(int studentId, int topicId, CancellationToken ct = default);
    Task<bool> RankTakenAsync(int studentId, int rank, int? excludeApplicationId = null, CancellationToken ct = default);
}
