using Thezio.Application.Common;
using Thezio.Application.DTOs;

namespace Thezio.Application.Services.Interfaces;

public interface ITopicManagementService
{
    Task<IReadOnlyList<TopicSummaryDto>> ListOwnAsync(Actor actor, CancellationToken ct = default);
    Task<ServiceResult<TopicFormDto>> GetForEditAsync(Actor actor, int topicId, CancellationToken ct = default);
    Task<ServiceResult<int>> CreateAsync(Actor actor, TopicFormDto dto, CancellationToken ct = default);
    Task<ServiceResult> UpdateAsync(Actor actor, TopicFormDto dto, CancellationToken ct = default);
    Task<ServiceResult> DeleteAsync(Actor actor, int topicId, CancellationToken ct = default);
}
