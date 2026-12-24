using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Thezio.Application.DTOs;
using Thezio.Application.Services.Interfaces;
using Thezio.Web.Infrastructure;

namespace Thezio.Web.Controllers;

[Authorize(Roles = Roles.Student)]
public class ApplicationsController : AppController
{
    private readonly IStudentApplicationService _applications;

    public ApplicationsController(IStudentApplicationService applications)
    {
        _applications = applications;
    }

    public async Task<IActionResult> Index(CancellationToken ct) =>
        View(await _applications.ListMineAsync(CurrentUserId, ct));

    [HttpGet]
    public async Task<IActionResult> Create(int topicId, CancellationToken ct)
    {
        var result = await _applications.PrepareNewAsync(CurrentUserId, topicId, ct);
        if (!result.Succeeded)
        {
            FlashError(result.Error!);
            return RedirectToAction("Index", "Topics");
        }
        return View(result.Value);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ApplicationFormDto dto, CancellationToken ct)
    {
        if (!ModelState.IsValid) return View(dto);

        var result = await _applications.ApplyAsync(CurrentUserId, dto, ct);
        if (AddErrors(result)) return View(dto);

        Flash("Application sent.");
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var result = await _applications.GetForEditAsync(CurrentUserId, id, ct);
        if (!result.Succeeded)
        {
            FlashError(result.Error!);
            return RedirectToAction(nameof(Index));
        }
        return View(result.Value);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ApplicationFormDto dto, CancellationToken ct)
    {
        dto.Id = id;
        if (!ModelState.IsValid) return View(dto);

        var result = await _applications.UpdateAsync(CurrentUserId, dto, ct);
        if (AddErrors(result)) return View(dto);

        Flash("Application updated.");
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var result = await _applications.GetForEditAsync(CurrentUserId, id, ct);
        if (!result.Succeeded)
        {
            FlashError(result.Error!);
            return RedirectToAction(nameof(Index));
        }
        return View(result.Value);
    }

    [HttpPost, ActionName(nameof(Delete)), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
    {
        var result = await _applications.WithdrawAsync(CurrentUserId, id, ct);
        if (result.Succeeded) Flash("Application withdrawn.");
        else FlashError(result.Error!);
        return RedirectToAction(nameof(Index));
    }
}
