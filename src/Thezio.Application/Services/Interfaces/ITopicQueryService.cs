using Thezio.Application.DTOs;

namespace Thezio.Application.Services.Interfaces;

public interface ITopicQueryService
{
    Task<IReadOnlyList<TopicSummaryDto>> SearchAsync(TopicFilterDto filter, CancellationToken ct = default);
    Task<TopicDetailsDto?> GetDetailsAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<string>> ListDepartmentsAsync(CancellationToken ct = default);
}
