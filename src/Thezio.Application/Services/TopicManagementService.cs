using Thezio.Application.Abstractions.Persistence;
using Thezio.Application.Common;
using Thezio.Application.DTOs;
using Thezio.Application.Mapping;
using Thezio.Application.Services.Interfaces;
using Thezio.Domain.Entities;
using Thezio.Domain.Enums;

namespace Thezio.Application.Services;

public class TopicManagementService : ITopicManagementService
{
    private readonly ITopicRepository _topics;
    private readonly IProfessorRepository _professors;
    private readonly IUnitOfWork _unitOfWork;

    public TopicManagementService(ITopicRepository topics, IProfessorRepository professors, IUnitOfWork unitOfWork)
    {
        _topics = topics;
        _professors = professors;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<TopicSummaryDto>> ListOwnAsync(Actor actor, CancellationToken ct = default)
    {
        if (actor.IsAdmin)
            return (await _topics.SearchAsync(null, null, false, ct)).Select(t => t.ToSummaryDto()).ToList();

        var professor = await _professors.GetByUserIdAsync(actor.UserId, ct);
        if (professor is null) return Array.Empty<TopicSummaryDto>();

        return (await _topics.ListByProfessorAsync(professor.Id, ct)).Select(t => t.ToSummaryDto()).ToList();
    }

    public async Task<ServiceResult<TopicFormDto>> GetForEditAsync(Actor actor, int topicId, CancellationToken ct = default)
    {
        var topic = await _topics.GetDetailsAsync(topicId, ct);
        if (topic is null) return ServiceResult<TopicFormDto>.Failure("Topic not found.");
        if (!await CanManageAsync(actor, topic, ct)) return ServiceResult<TopicFormDto>.Failure("You can only manage your own topics.");

        return ServiceResult<TopicFormDto>.Success(topic.ToFormDto());
    }

    public async Task<ServiceResult<int>> CreateAsync(Actor actor, TopicFormDto dto, CancellationToken ct = default)
    {
        var professor = await _professors.GetByUserIdAsync(actor.UserId, ct);
        if (professor is null) return ServiceResult<int>.Failure("Only professors can propose topics.");

        var topic = new Topic
        {
            ProfessorId = professor.Id,
            Title = dto.Title.Trim(),
            Description = dto.Description.Trim(),
            RequiredSkills = dto.RequiredSkills?.Trim(),
            Slots = dto.Slots,
            Status = dto.Status
        };

        await _topics.AddAsync(topic, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        return ServiceResult<int>.Success(topic.Id);
    }

    public async Task<ServiceResult> UpdateAsync(Actor actor, TopicFormDto dto, CancellationToken ct = default)
    {
        var topic = await _topics.GetDetailsAsync(dto.Id, ct);
        if (topic is null) return ServiceResult.Failure("Topic not found.");
        if (!await CanManageAsync(actor, topic, ct)) return ServiceResult.Failure("You can only manage your own topics.");

        var accepted = topic.Applications.Count(a => a.Status == ApplicationStatus.Accepted);
        if (dto.Slots < accepted)
            return ServiceResult.Failure($"This topic already has {accepted} accepted student(s); slots cannot go below that.");

        topic.Title = dto.Title.Trim();
        topic.Description = dto.Description.Trim();
        topic.RequiredSkills = dto.RequiredSkills?.Trim();
        topic.Slots = dto.Slots;
        topic.Status = dto.Status;

        _topics.Update(topic);
        await _unitOfWork.SaveChangesAsync(ct);
        return ServiceResult.Success();
    }

    public async Task<ServiceResult> DeleteAsync(Actor actor, int topicId, CancellationToken ct = default)
    {
        var topic = await _topics.GetDetailsAsync(topicId, ct);
        if (topic is null) return ServiceResult.Failure("Topic not found.");
        if (!await CanManageAsync(actor, topic, ct)) return ServiceResult.Failure("You can only manage your own topics.");
        if (topic.Applications.Any(a => a.Status == ApplicationStatus.Accepted))
            return ServiceResult.Failure("A topic with accepted students cannot be deleted. Close it instead.");

        _topics.Remove(topic);
        await _unitOfWork.SaveChangesAsync(ct);
        return ServiceResult.Success();
    }

    private async Task<bool> CanManageAsync(Actor actor, Topic topic, CancellationToken ct)
    {
        if (actor.IsAdmin) return true;
        var professor = await _professors.GetByUserIdAsync(actor.UserId, ct);
        return professor is not null && professor.Id == topic.ProfessorId;
    }
}
