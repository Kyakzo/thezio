using System.ComponentModel.DataAnnotations;
using Thezio.Domain.Enums;

namespace Thezio.Application.DTOs;

public class LoginDto
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;
}

public class RegisterStudentDto
{
    [Required, StringLength(100), Display(Name = "Full name")]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(20), Display(Name = "Student number")]
    public string StudentNumber { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Specialization { get; set; } = string.Empty;

    [Range(1.0, 10.0), Display(Name = "GPA (1-10)")]
    public decimal Gpa { get; set; }

    [Required, StringLength(100, MinimumLength = 6), DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Required, DataType(DataType.Password), Compare(nameof(Password)), Display(Name = "Confirm password")]
    public string ConfirmPassword { get; set; } = string.Empty;
}

/// Identity of a signed-in user, used to build the auth cookie
public record AuthenticatedUserDto(int UserId, string Email, string FullName, UserRole Role);
