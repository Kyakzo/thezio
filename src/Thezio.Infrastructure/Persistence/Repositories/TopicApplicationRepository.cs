using Microsoft.EntityFrameworkCore;
using Thezio.Application.Abstractions.Persistence;
using Thezio.Domain.Entities;

namespace Thezio.Infrastructure.Persistence.Repositories;

public class TopicApplicationRepository : Repository<TopicApplication>, ITopicApplicationRepository
{
    public TopicApplicationRepository(AppDbContext context) : base(context)
    {
    }

    private IQueryable<TopicApplication> WithDetails() =>
        Set.Include(a => a.Student).ThenInclude(s => s.User)
           .Include(a => a.Topic).ThenInclude(t => t.Professor).ThenInclude(p => p.User);

    public async Task<IReadOnlyList<TopicApplication>> ListByStudentAsync(int studentId, CancellationToken ct = default) =>
        await WithDetails().AsNoTracking().Where(a => a.StudentId == studentId).OrderBy(a => a.PreferenceRank).ToListAsync(ct);

    public async Task<IReadOnlyList<TopicApplication>> ListByProfessorAsync(int professorId, CancellationToken ct = default) =>
        await WithDetails().AsNoTracking()
            .Where(a => a.Topic.ProfessorId == professorId)
            .OrderBy(a => a.Topic.Title).ThenBy(a => a.PreferenceRank)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<TopicApplication>> ListAllWithDetailsAsync(CancellationToken ct = default) =>
        await WithDetails().OrderBy(a => a.Topic.Title).ThenBy(a => a.PreferenceRank).ToListAsync(ct);

    public Task<TopicApplication?> GetWithDetailsAsync(int id, CancellationToken ct = default) =>
        WithDetails().FirstOrDefaultAsync(a => a.Id == id, ct);

    public Task<bool> ExistsAsync(int studentId, int topicId, CancellationToken ct = default) =>
        Set.AnyAsync(a => a.StudentId == studentId && a.TopicId == topicId, ct);

    public Task<bool> RankTakenAsync(int studentId, int rank, int? excludeApplicationId = null, CancellationToken ct = default) =>
        Set.AnyAsync(a => a.StudentId == studentId && a.PreferenceRank == rank && (excludeApplicationId == null || a.Id != excludeApplicationId), ct);
}
