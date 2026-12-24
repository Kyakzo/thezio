using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Thezio.Application.DTOs;
using Thezio.Application.Services.Interfaces;
using Thezio.Web.Infrastructure;

namespace Thezio.Web.Controllers;

[Authorize(Roles = Roles.ProfessorOrAdmin)]
public class ReviewsController : AppController
{
    private readonly IApplicationReviewService _reviews;

    public ReviewsController(IApplicationReviewService reviews)
    {
        _reviews = reviews;
    }

    public async Task<IActionResult> Index(CancellationToken ct) =>
        View(await _reviews.ListApplicantsAsync(CurrentActor, ct));

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Score(ScoreApplicationDto dto, CancellationToken ct)
    {
        var result = ModelState.IsValid
            ? await _reviews.ScoreAsync(CurrentActor, dto, ct)
            : Application.Common.ServiceResult.Failure("Score must be between 0 and 10.");

        if (result.Succeeded) Flash("Score saved.");
        else FlashError(result.Error!);
        return RedirectToAction(nameof(Index));
    }
}
