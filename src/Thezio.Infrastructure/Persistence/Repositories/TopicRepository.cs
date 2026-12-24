using Microsoft.EntityFrameworkCore;
using Thezio.Application.Abstractions.Persistence;
using Thezio.Domain.Entities;
using Thezio.Domain.Enums;

namespace Thezio.Infrastructure.Persistence.Repositories;

public class TopicRepository : Repository<Topic>, ITopicRepository
{
    public TopicRepository(AppDbContext context) : base(context)
    {
    }

    private IQueryable<Topic> WithDetails() =>
        Set.Include(t => t.Professor).ThenInclude(p => p.User).Include(t => t.Applications);

    public async Task<IReadOnlyList<Topic>> SearchAsync(string? searchTerm, string? department, bool onlyOpen, CancellationToken ct = default)
    {
        var query = WithDetails().AsNoTracking();

        if (onlyOpen) query = query.Where(t => t.Status == TopicStatus.Open);
        if (!string.IsNullOrWhiteSpace(department)) query = query.Where(t => t.Professor.Department == department);
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = $"%{searchTerm.ToLower()}%";
            query = query.Where(t =>
                EF.Functions.Like(t.Title.ToLower(), term) ||
                EF.Functions.Like(t.Description.ToLower(), term) ||
                (t.RequiredSkills != null && EF.Functions.Like(t.RequiredSkills.ToLower(), term)) ||
                EF.Functions.Like(t.Professor.User.FullName.ToLower(), term));
        }

        return await query.OrderBy(t => t.Title).ToListAsync(ct);
    }

    public Task<Topic?> GetDetailsAsync(int id, CancellationToken ct = default) =>
        WithDetails().FirstOrDefaultAsync(t => t.Id == id, ct);

    public async Task<IReadOnlyList<Topic>> ListByProfessorAsync(int professorId, CancellationToken ct = default) =>
        await WithDetails().AsNoTracking().Where(t => t.ProfessorId == professorId).OrderBy(t => t.Title).ToListAsync(ct);

    public async Task<IReadOnlyList<string>> ListDepartmentsAsync(CancellationToken ct = default) =>
        await Context.Professors.Select(p => p.Department).Distinct().OrderBy(d => d).ToListAsync(ct);
}
