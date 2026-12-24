using Thezio.Application.Abstractions.Persistence;
using Thezio.Application.Common;
using Thezio.Application.DTOs;
using Thezio.Application.Mapping;
using Thezio.Application.Services.Interfaces;

namespace Thezio.Application.Services;

public class ApplicationReviewService : IApplicationReviewService
{
    private readonly ITopicApplicationRepository _applications;
    private readonly IProfessorRepository _professors;
    private readonly IUnitOfWork _unitOfWork;

    public ApplicationReviewService(ITopicApplicationRepository applications, IProfessorRepository professors, IUnitOfWork unitOfWork)
    {
        _applications = applications;
        _professors = professors;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<ApplicantDto>> ListApplicantsAsync(Actor actor, CancellationToken ct = default)
    {
        if (actor.IsAdmin)
            return (await _applications.ListAllWithDetailsAsync(ct)).Select(a => a.ToApplicantDto()).ToList();

        var professor = await _professors.GetByUserIdAsync(actor.UserId, ct);
        if (professor is null) return Array.Empty<ApplicantDto>();

        return (await _applications.ListByProfessorAsync(professor.Id, ct)).Select(a => a.ToApplicantDto()).ToList();
    }

    public async Task<ServiceResult> ScoreAsync(Actor actor, ScoreApplicationDto dto, CancellationToken ct = default)
    {
        if (dto.Score is < 0 or > 10) return ServiceResult.Failure("Score must be between 0 and 10.");

        var app = await _applications.GetWithDetailsAsync(dto.Id, ct);
        if (app is null) return ServiceResult.Failure("Application not found.");

        if (!actor.IsAdmin)
        {
            var professor = await _professors.GetByUserIdAsync(actor.UserId, ct);
            if (professor is null || app.Topic.ProfessorId != professor.Id)
                return ServiceResult.Failure("You can only score applications to your own topics.");
        }

        app.ProfessorScore = dto.Score;
        _applications.Update(app);
        await _unitOfWork.SaveChangesAsync(ct);
        return ServiceResult.Success();
    }
}
