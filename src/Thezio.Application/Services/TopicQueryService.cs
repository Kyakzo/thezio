using Thezio.Application.Abstractions.Persistence;
using Thezio.Application.DTOs;
using Thezio.Application.Mapping;
using Thezio.Application.Services.Interfaces;

namespace Thezio.Application.Services;

public class TopicQueryService : ITopicQueryService
{
    private readonly ITopicRepository _topics;

    public TopicQueryService(ITopicRepository topics)
    {
        _topics = topics;
    }

    public async Task<IReadOnlyList<TopicSummaryDto>> SearchAsync(TopicFilterDto filter, CancellationToken ct = default)
    {
        var topics = await _topics.SearchAsync(filter.Search?.Trim(), filter.Department, filter.OnlyOpen, ct);
        return topics.Select(t => t.ToSummaryDto()).ToList();
    }

    public async Task<TopicDetailsDto?> GetDetailsAsync(int id, CancellationToken ct = default)
    {
        var topic = await _topics.GetDetailsAsync(id, ct);
        return topic?.ToDetailsDto();
    }

    public Task<IReadOnlyList<string>> ListDepartmentsAsync(CancellationToken ct = default) =>
        _topics.ListDepartmentsAsync(ct);
}
