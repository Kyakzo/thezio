using Thezio.Application.Common;
using Thezio.Application.DTOs;

namespace Thezio.Application.Services.Interfaces;

public interface IApplicationReviewService
{
    Task<IReadOnlyList<ApplicantDto>> ListApplicantsAsync(Actor actor, CancellationToken ct = default);
    Task<ServiceResult> ScoreAsync(Actor actor, ScoreApplicationDto dto, CancellationToken ct = default);
}
