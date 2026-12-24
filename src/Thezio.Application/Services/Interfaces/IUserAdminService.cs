using Thezio.Application.Common;
using Thezio.Application.DTOs;

namespace Thezio.Application.Services.Interfaces;

public interface IUserAdminService
{
    Task<IReadOnlyList<UserListItemDto>> ListAsync(CancellationToken ct = default);
    Task<UserFormDto?> GetForEditAsync(int userId, CancellationToken ct = default);
    Task<ServiceResult<int>> CreateAsync(UserFormDto dto, CancellationToken ct = default);
    Task<ServiceResult> UpdateAsync(UserFormDto dto, CancellationToken ct = default);
    Task<ServiceResult> DeleteAsync(int userId, int currentUserId, CancellationToken ct = default);
}
