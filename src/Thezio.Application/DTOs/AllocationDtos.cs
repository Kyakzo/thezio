using System.ComponentModel.DataAnnotations;
using Thezio.Domain.Enums;

namespace Thezio.Application.DTOs;

public record StrategyOptionDto(string Key, string DisplayName, string Description);

public record AllocationRoundSummaryDto(
    int Id,
    string Name,
    string StrategyName,
    RoundStatus Status,
    int AssignedCount,
    DateTime CreatedAt,
    DateTime? PublishedAt);

public record AssignmentDto(
    string StudentName,
    string StudentNumber,
    decimal Gpa,
    string TopicTitle,
    string ProfessorName,
    int? PreferenceRank);

public record AllocationRoundDetailsDto(
    int Id,
    string Name,
    string StrategyName,
    RoundStatus Status,
    DateTime CreatedAt,
    DateTime? PublishedAt,
    IReadOnlyList<AssignmentDto> Assignments,
    IReadOnlyList<string> UnassignedStudents);

public class CreateRoundDto
{
    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, Display(Name = "Matching strategy")]
    public string StrategyKey { get; set; } = string.Empty;
}

public record MyAssignmentDto(string TopicTitle, string ProfessorName, string RoundName);
