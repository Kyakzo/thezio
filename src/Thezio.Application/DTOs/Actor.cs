using Thezio.Domain.Enums;

namespace Thezio.Application.DTOs;

/// services enforce ownership rules
public record Actor(int UserId, UserRole Role)
{
    public bool IsAdmin => Role == UserRole.Admin;
}
