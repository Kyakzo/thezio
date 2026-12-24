using Thezio.Application.Common;
using Thezio.Application.DTOs;

namespace Thezio.Application.Services.Interfaces;

public interface IAuthService
{
    Task<ServiceResult<AuthenticatedUserDto>> LoginAsync(LoginDto dto, CancellationToken ct = default);
    Task<ServiceResult<AuthenticatedUserDto>> RegisterStudentAsync(RegisterStudentDto dto, CancellationToken ct = default);
}
