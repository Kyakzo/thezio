using System.ComponentModel.DataAnnotations;
using Thezio.Domain.Enums;

namespace Thezio.Application.DTOs;

public record UserListItemDto(
    int Id,
    string FullName,
    string Email,
    UserRole Role,
    string Details);

public class UserFormDto
{
    public int Id { get; set; }

    [Required, StringLength(100), Display(Name = "Full name")]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(150)]
    public string Email { get; set; } = string.Empty;

    public UserRole Role { get; set; } = UserRole.Student;

    [StringLength(100, MinimumLength = 6), DataType(DataType.Password)]
    [Display(Name = "Password (leave empty to keep the current one)")]
    public string? Password { get; set; }

    // Student fields
    [StringLength(20), Display(Name = "Student number")]
    public string? StudentNumber { get; set; }

    [StringLength(100)]
    public string? Specialization { get; set; }

    [Range(1.0, 10.0), Display(Name = "GPA")]
    public decimal? Gpa { get; set; }

    // Professor fields
    [StringLength(50), Display(Name = "Academic title")]
    public string? Title { get; set; }

    [StringLength(100)]
    public string? Department { get; set; }
}
