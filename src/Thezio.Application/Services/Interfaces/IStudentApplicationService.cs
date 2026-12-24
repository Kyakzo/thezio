using Thezio.Application.Common;
using Thezio.Application.DTOs;

namespace Thezio.Application.Services.Interfaces;

public interface IStudentApplicationService
{
    Task<IReadOnlyList<StudentApplicationDto>> ListMineAsync(int userId, CancellationToken ct = default);
    Task<ServiceResult<ApplicationFormDto>> PrepareNewAsync(int userId, int topicId, CancellationToken ct = default);
    Task<ServiceResult<ApplicationFormDto>> GetForEditAsync(int userId, int applicationId, CancellationToken ct = default);
    Task<ServiceResult> ApplyAsync(int userId, ApplicationFormDto dto, CancellationToken ct = default);
    Task<ServiceResult> UpdateAsync(int userId, ApplicationFormDto dto, CancellationToken ct = default);
    Task<ServiceResult> WithdrawAsync(int userId, int applicationId, CancellationToken ct = default);
    Task<MyAssignmentDto?> GetMyAssignmentAsync(int userId, CancellationToken ct = default);
}
