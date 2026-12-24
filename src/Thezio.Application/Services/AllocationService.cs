using Thezio.Application.Abstractions.Persistence;
using Thezio.Application.Common;
using Thezio.Application.DTOs;
using Thezio.Application.Mapping;
using Thezio.Application.Matching;
using Thezio.Application.Services.Interfaces;
using Thezio.Domain.Entities;
using Thezio.Domain.Enums;

namespace Thezio.Application.Services;

/// Runs a matching strategy over current applications and stores the result as a round.

public class AllocationService : IAllocationService
{
    private readonly IAllocationRoundRepository _rounds;
    private readonly ITopicApplicationRepository _applications;
    private readonly ITopicRepository _topics;
    private readonly IStudentRepository _students;
    private readonly IMatchingStrategyProvider _strategies;
    private readonly IUnitOfWork _unitOfWork;

    public AllocationService(
        IAllocationRoundRepository rounds,
        ITopicApplicationRepository applications,
        ITopicRepository topics,
        IStudentRepository students,
        IMatchingStrategyProvider strategies,
        IUnitOfWork unitOfWork)
    {
        _rounds = rounds;
        _applications = applications;
        _topics = topics;
        _students = students;
        _strategies = strategies;
        _unitOfWork = unitOfWork;
    }

    public IReadOnlyList<StrategyOptionDto> GetStrategies() =>
        _strategies.GetAll().Select(s => new StrategyOptionDto(s.Key, s.DisplayName, s.Description)).ToList();

    public async Task<IReadOnlyList<AllocationRoundSummaryDto>> ListRoundsAsync(CancellationToken ct = default)
    {
        var rounds = await _rounds.ListWithCountsAsync(ct);
        return rounds.Select(r => new AllocationRoundSummaryDto(
            r.Id, r.Name, StrategyName(r.StrategyKey), r.Status, r.Assignments.Count, r.CreatedAt, r.PublishedAt)).ToList();
    }

    public async Task<AllocationRoundDetailsDto?> GetDetailsAsync(int roundId, CancellationToken ct = default)
    {
        var round = await _rounds.GetWithAssignmentsAsync(roundId, ct);
        if (round is null) return null;

        var applications = await _applications.ListAllWithDetailsAsync(ct);
        var rankLookup = applications.ToDictionary(a => (a.StudentId, a.TopicId), a => a.PreferenceRank);

        var assignments = round.Assignments
            .OrderBy(a => a.Topic.Title).ThenBy(a => a.Student.User.FullName)
            .Select(a => new AssignmentDto(
                a.Student.User.FullName,
                a.Student.StudentNumber,
                a.Student.Gpa,
                a.Topic.Title,
                a.Topic.Professor.DisplayName(),
                rankLookup.TryGetValue((a.StudentId, a.TopicId), out var rank) ? rank : null))
            .ToList();

        var assignedIds = round.Assignments.Select(a => a.StudentId).ToHashSet();
        var unassigned = applications
            .Where(a => !assignedIds.Contains(a.StudentId))
            .Select(a => a.Student.User.FullName)
            .Distinct()
            .OrderBy(n => n)
            .ToList();

        return new AllocationRoundDetailsDto(round.Id, round.Name, StrategyName(round.StrategyKey), round.Status,
            round.CreatedAt, round.PublishedAt, assignments, unassigned);
    }

    public async Task<ServiceResult<int>> CreateAndRunAsync(CreateRoundDto dto, CancellationToken ct = default)
    {
        var strategy = _strategies.Find(dto.StrategyKey);
        if (strategy is null) return ServiceResult<int>.Failure("Unknown matching strategy.");

        var input = await BuildInputAsync(ct);
        if (input.Preferences.Count == 0) return ServiceResult<int>.Failure("There are no applications to allocate yet.");

        var result = strategy.Match(input);

        var round = new AllocationRound
        {
            Name = dto.Name.Trim(),
            StrategyKey = strategy.Key,
            Assignments = result.Pairs.Select(p => new Assignment { StudentId = p.StudentId, TopicId = p.TopicId }).ToList()
        };

        await _rounds.AddAsync(round, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        return ServiceResult<int>.Success(round.Id);
    }

    public async Task<ServiceResult> PublishAsync(int roundId, CancellationToken ct = default)
    {
        var round = await _rounds.GetWithAssignmentsAsync(roundId, ct);
        if (round is null) return ServiceResult.Failure("Round not found.");
        if (round.Status == RoundStatus.Published) return ServiceResult.Failure("This round is already published.");

        // Only one published round at a time.
        foreach (var other in await _rounds.ListAsync(ct))
        {
            if (other.Id != round.Id && other.Status == RoundStatus.Published)
            {
                other.Status = RoundStatus.Draft;
                other.PublishedAt = null;
                _rounds.Update(other);
            }
        }

        round.Status = RoundStatus.Published;
        round.PublishedAt = DateTime.UtcNow;
        _rounds.Update(round);

        var matched = round.Assignments.Select(a => (a.StudentId, a.TopicId)).ToHashSet();
        foreach (var app in await _applications.ListAllWithDetailsAsync(ct))
        {
            app.Status = matched.Contains((app.StudentId, app.TopicId)) ? ApplicationStatus.Accepted : ApplicationStatus.Rejected;
            _applications.Update(app);
        }

        await _unitOfWork.SaveChangesAsync(ct);
        return ServiceResult.Success();
    }

    public async Task<ServiceResult> DeleteAsync(int roundId, CancellationToken ct = default)
    {
        var round = await _rounds.GetByIdAsync(roundId, ct);
        if (round is null) return ServiceResult.Failure("Round not found.");
        if (round.Status == RoundStatus.Published)
            return ServiceResult.Failure("A published round cannot be deleted. Publish another round first.");

        _rounds.Remove(round);
        await _unitOfWork.SaveChangesAsync(ct);
        return ServiceResult.Success();
    }

    private async Task<MatchingInput> BuildInputAsync(CancellationToken ct)
    {
        var topics = await _topics.SearchAsync(null, null, onlyOpen: true, ct);
        var students = await _students.ListAsync(ct);
        var applications = await _applications.ListAllWithDetailsAsync(ct);

        return new MatchingInput(
            topics.Select(t => new MatchingTopic(t.Id, t.Slots)).ToList(),
            students.Select(s => new MatchingStudent(s.Id, s.Gpa)).ToList(),
            applications.Select(a => new MatchingPreference(a.StudentId, a.TopicId, a.PreferenceRank, a.ProfessorScore, a.CreatedAt)).ToList());
    }

    private string StrategyName(string key) => _strategies.Find(key)?.DisplayName ?? key;
}
