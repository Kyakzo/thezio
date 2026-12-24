using Thezio.Application.Abstractions.Persistence;
using Thezio.Application.Common;
using Thezio.Application.DTOs;
using Thezio.Application.Mapping;
using Thezio.Application.Services.Interfaces;
using Thezio.Domain.Entities;
using Thezio.Domain.Enums;

namespace Thezio.Application.Services;

public class StudentApplicationService : IStudentApplicationService
{
    public const int MaxApplicationsPerStudent = 5;

    private readonly ITopicApplicationRepository _applications;
    private readonly IStudentRepository _students;
    private readonly ITopicRepository _topics;
    private readonly IAllocationRoundRepository _rounds;
    private readonly IUnitOfWork _unitOfWork;

    public StudentApplicationService(
        ITopicApplicationRepository applications,
        IStudentRepository students,
        ITopicRepository topics,
        IAllocationRoundRepository rounds,
        IUnitOfWork unitOfWork)
    {
        _applications = applications;
        _students = students;
        _topics = topics;
        _rounds = rounds;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<StudentApplicationDto>> ListMineAsync(int userId, CancellationToken ct = default)
    {
        var student = await _students.GetByUserIdAsync(userId, ct);
        if (student is null) return Array.Empty<StudentApplicationDto>();

        var apps = await _applications.ListByStudentAsync(student.Id, ct);
        return apps.Select(a => a.ToStudentDto()).ToList();
    }

    public async Task<ServiceResult<ApplicationFormDto>> PrepareNewAsync(int userId, int topicId, CancellationToken ct = default)
    {
        var student = await _students.GetByUserIdAsync(userId, ct);
        if (student is null) return ServiceResult<ApplicationFormDto>.Failure("Only students can apply.");

        var topic = await _topics.GetByIdAsync(topicId, ct);
        if (topic is null) return ServiceResult<ApplicationFormDto>.Failure("Topic not found.");

        var mine = await _applications.ListByStudentAsync(student.Id, ct);
        var nextRank = Enumerable.Range(1, MaxApplicationsPerStudent).FirstOrDefault(r => mine.All(a => a.PreferenceRank != r));

        return ServiceResult<ApplicationFormDto>.Success(new ApplicationFormDto
        {
            TopicId = topic.Id,
            TopicTitle = topic.Title,
            PreferenceRank = nextRank == 0 ? 1 : nextRank
        });
    }

    public async Task<ServiceResult<ApplicationFormDto>> GetForEditAsync(int userId, int applicationId, CancellationToken ct = default)
    {
        var (app, error) = await LoadOwnAsync(userId, applicationId, ct);
        if (app is null) return ServiceResult<ApplicationFormDto>.Failure(error!);

        return ServiceResult<ApplicationFormDto>.Success(new ApplicationFormDto
        {
            Id = app.Id,
            TopicId = app.TopicId,
            TopicTitle = app.Topic.Title,
            PreferenceRank = app.PreferenceRank,
            Motivation = app.Motivation
        });
    }

    public async Task<ServiceResult> ApplyAsync(int userId, ApplicationFormDto dto, CancellationToken ct = default)
    {
        var student = await _students.GetByUserIdAsync(userId, ct);
        if (student is null) return ServiceResult.Failure("Only students can apply.");
        if (await IsAllocationPublishedAsync(ct)) return ServiceResult.Failure("Allocation results are published; applications are closed.");

        var topic = await _topics.GetByIdAsync(dto.TopicId, ct);
        if (topic is null) return ServiceResult.Failure("Topic not found.");
        if (topic.Status != TopicStatus.Open) return ServiceResult.Failure("This topic is closed.");

        if (await _applications.ExistsAsync(student.Id, topic.Id, ct))
            return ServiceResult.Failure("You already applied to this topic.");

        var mine = await _applications.ListByStudentAsync(student.Id, ct);
        if (mine.Count >= MaxApplicationsPerStudent)
            return ServiceResult.Failure($"You can apply to at most {MaxApplicationsPerStudent} topics.");

        var rankCheck = await ValidateRankAsync(student.Id, dto.PreferenceRank, null, ct);
        if (!rankCheck.Succeeded) return rankCheck;

        await _applications.AddAsync(new TopicApplication
        {
            StudentId = student.Id,
            TopicId = topic.Id,
            PreferenceRank = dto.PreferenceRank,
            Motivation = dto.Motivation.Trim()
        }, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        return ServiceResult.Success();
    }

    public async Task<ServiceResult> UpdateAsync(int userId, ApplicationFormDto dto, CancellationToken ct = default)
    {
        var (app, error) = await LoadOwnAsync(userId, dto.Id, ct);
        if (app is null) return ServiceResult.Failure(error!);
        if (app.Status != ApplicationStatus.Pending) return ServiceResult.Failure("Only pending applications can be changed.");

        var rankCheck = await ValidateRankAsync(app.StudentId, dto.PreferenceRank, app.Id, ct);
        if (!rankCheck.Succeeded) return rankCheck;

        app.PreferenceRank = dto.PreferenceRank;
        app.Motivation = dto.Motivation.Trim();
        _applications.Update(app);
        await _unitOfWork.SaveChangesAsync(ct);
        return ServiceResult.Success();
    }

    public async Task<ServiceResult> WithdrawAsync(int userId, int applicationId, CancellationToken ct = default)
    {
        var (app, error) = await LoadOwnAsync(userId, applicationId, ct);
        if (app is null) return ServiceResult.Failure(error!);
        if (app.Status == ApplicationStatus.Accepted)
            return ServiceResult.Failure("An accepted application cannot be withdrawn. Contact the secretariat.");

        _applications.Remove(app);
        await _unitOfWork.SaveChangesAsync(ct);
        return ServiceResult.Success();
    }

    public async Task<MyAssignmentDto?> GetMyAssignmentAsync(int userId, CancellationToken ct = default)
    {
        var student = await _students.GetByUserIdAsync(userId, ct);
        if (student is null) return null;

        var round = await _rounds.GetLatestPublishedAsync(ct);
        var assignment = round?.Assignments.FirstOrDefault(a => a.StudentId == student.Id);
        if (round is null || assignment is null) return null;

        return new MyAssignmentDto(assignment.Topic.Title, assignment.Topic.Professor.DisplayName(), round.Name);
    }

    private async Task<(TopicApplication? App, string? Error)> LoadOwnAsync(int userId, int applicationId, CancellationToken ct)
    {
        var student = await _students.GetByUserIdAsync(userId, ct);
        if (student is null) return (null, "Only students have applications.");

        var app = await _applications.GetWithDetailsAsync(applicationId, ct);
        if (app is null || app.StudentId != student.Id) return (null, "Application not found.");
        return (app, null);
    }

    private async Task<ServiceResult> ValidateRankAsync(int studentId, int rank, int? excludeId, CancellationToken ct)
    {
        if (rank < 1 || rank > MaxApplicationsPerStudent)
            return ServiceResult.Failure($"Rank must be between 1 and {MaxApplicationsPerStudent}.");
        if (await _applications.RankTakenAsync(studentId, rank, excludeId, ct))
            return ServiceResult.Failure($"You already used rank {rank} for another topic.");
        return ServiceResult.Success();
    }

    private async Task<bool> IsAllocationPublishedAsync(CancellationToken ct) =>
        await _rounds.GetLatestPublishedAsync(ct) is not null;
}
