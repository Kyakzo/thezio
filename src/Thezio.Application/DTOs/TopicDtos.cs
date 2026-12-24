using System.ComponentModel.DataAnnotations;
using Thezio.Domain.Enums;

namespace Thezio.Application.DTOs;

public record TopicSummaryDto(
    int Id,
    string Title,
    string ProfessorName,
    string Department,
    int Slots,
    int ApplicantCount,
    TopicStatus Status);

public record TopicDetailsDto(
    int Id,
    string Title,
    string Description,
    string? RequiredSkills,
    int Slots,
    TopicStatus Status,
    int ProfessorId,
    string ProfessorName,
    string Department,
    int ApplicantCount,
    DateTime CreatedAt);

public record TopicFilterDto(string? Search, string? Department, bool OnlyOpen);

public class TopicFormDto
{
    public int Id { get; set; }

    [Required, StringLength(200, MinimumLength = 5)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(4000, MinimumLength = 20)]
    public string Description { get; set; } = string.Empty;

    [StringLength(500), Display(Name = "Required skills")]
    public string? RequiredSkills { get; set; }

    [Range(1, 10)]
    public int Slots { get; set; } = 1;

    public TopicStatus Status { get; set; } = TopicStatus.Open;
}
