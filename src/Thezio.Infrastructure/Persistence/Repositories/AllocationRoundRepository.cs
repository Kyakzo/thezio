using Microsoft.EntityFrameworkCore;
using Thezio.Application.Abstractions.Persistence;
using Thezio.Domain.Entities;
using Thezio.Domain.Enums;

namespace Thezio.Infrastructure.Persistence.Repositories;

public class AllocationRoundRepository : Repository<AllocationRound>, IAllocationRoundRepository
{
    public AllocationRoundRepository(AppDbContext context) : base(context)
    {
    }

    private IQueryable<AllocationRound> WithAssignments() =>
        Set.Include(r => r.Assignments).ThenInclude(a => a.Student).ThenInclude(s => s.User)
           .Include(r => r.Assignments).ThenInclude(a => a.Topic).ThenInclude(t => t.Professor).ThenInclude(p => p.User);

    public Task<AllocationRound?> GetWithAssignmentsAsync(int id, CancellationToken ct = default) =>
        WithAssignments().FirstOrDefaultAsync(r => r.Id == id, ct);

    public async Task<IReadOnlyList<AllocationRound>> ListWithCountsAsync(CancellationToken ct = default) =>
        await Set.AsNoTracking().Include(r => r.Assignments).OrderByDescending(r => r.CreatedAt).ToListAsync(ct);

    public Task<AllocationRound?> GetLatestPublishedAsync(CancellationToken ct = default) =>
        WithAssignments().AsNoTracking()
            .Where(r => r.Status == RoundStatus.Published)
            .OrderByDescending(r => r.PublishedAt)
            .FirstOrDefaultAsync(ct);
}
