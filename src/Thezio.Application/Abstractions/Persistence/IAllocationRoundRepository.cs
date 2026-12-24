using Thezio.Domain.Entities;

namespace Thezio.Application.Abstractions.Persistence;

public interface IAllocationRoundRepository : IRepository<AllocationRound>
{
    Task<AllocationRound?> GetWithAssignmentsAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<AllocationRound>> ListWithCountsAsync(CancellationToken ct = default);
    Task<AllocationRound?> GetLatestPublishedAsync(CancellationToken ct = default);
}
