using System.ComponentModel.DataAnnotations;
using Thezio.Domain.Enums;

namespace Thezio.Application.DTOs;

public record StudentApplicationDto(
    int Id,
    int TopicId,
    string TopicTitle,
    string ProfessorName,
    int PreferenceRank,
    string Motivation,
    ApplicationStatus Status,
    DateTime CreatedAt);

public record ApplicantDto(
    int Id,
    int TopicId,
    string TopicTitle,
    string StudentName,
    string StudentNumber,
    decimal Gpa,
    int PreferenceRank,
    string Motivation,
    int? ProfessorScore,
    ApplicationStatus Status);

public class ApplicationFormDto
{
    public int Id { get; set; }

    public int TopicId { get; set; }

    public string? TopicTitle { get; set; }

    [Range(1, 10), Display(Name = "Preference rank (1 = first choice)")]
    public int PreferenceRank { get; set; } = 1;

    [Required, StringLength(2000, MinimumLength = 20)]
    public string Motivation { get; set; } = string.Empty;
}

public class ScoreApplicationDto
{
    public int Id { get; set; }

    [Range(0, 10), Display(Name = "Score (0-10)")]
    public int Score { get; set; }
}
