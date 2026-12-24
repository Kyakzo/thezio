using Thezio.Application.Common;
using Thezio.Application.DTOs;

namespace Thezio.Application.Services.Interfaces;

public interface IAllocationService
{
    IReadOnlyList<StrategyOptionDto> GetStrategies();
    Task<IReadOnlyList<AllocationRoundSummaryDto>> ListRoundsAsync(CancellationToken ct = default);
    Task<AllocationRoundDetailsDto?> GetDetailsAsync(int roundId, CancellationToken ct = default);
    Task<ServiceResult<int>> CreateAndRunAsync(CreateRoundDto dto, CancellationToken ct = default);
    Task<ServiceResult> PublishAsync(int roundId, CancellationToken ct = default);
    Task<ServiceResult> DeleteAsync(int roundId, CancellationToken ct = default);
}
