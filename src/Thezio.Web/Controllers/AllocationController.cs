using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Thezio.Application.Services.Interfaces;
using Thezio.Web.Infrastructure;
using Thezio.Web.ViewModels;

namespace Thezio.Web.Controllers;

[Authorize(Roles = Roles.Admin)]
public class AllocationController : AppController
{
    private readonly IAllocationService _allocation;

    public AllocationController(IAllocationService allocation)
    {
        _allocation = allocation;
    }

    public async Task<IActionResult> Index(CancellationToken ct) =>
        View(new AllocationIndexViewModel
        {
            Rounds = await _allocation.ListRoundsAsync(ct),
            Strategies = _allocation.GetStrategies()
        });

    [HttpGet]
    public IActionResult Create() =>
        View(new CreateRoundViewModel
        {
            Form = new() { Name = $"Round {DateTime.Now:yyyy-MM-dd HH:mm}" },
            Strategies = _allocation.GetStrategies()
        });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateRoundViewModel model, CancellationToken ct)
    {
        model.Strategies = _allocation.GetStrategies();
        if (!ModelState.IsValid) return View(model);

        var result = await _allocation.CreateAndRunAsync(model.Form, ct);
        if (AddErrors(result)) return View(model);

        Flash("Matching finished. Review the result, then publish it.");
        return RedirectToAction(nameof(Details), new { id = result.Value });
    }

    public async Task<IActionResult> Details(int id, CancellationToken ct)
    {
        var round = await _allocation.GetDetailsAsync(id, ct);
        return round is null ? NotFound() : View(round);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Publish(int id, CancellationToken ct)
    {
        var result = await _allocation.PublishAsync(id, ct);
        if (result.Succeeded) Flash("Round published. Students can now see their topic.");
        else FlashError(result.Error!);
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var result = await _allocation.DeleteAsync(id, ct);
        if (result.Succeeded) Flash("Round deleted.");
        else FlashError(result.Error!);
        return RedirectToAction(nameof(Index));
    }
}
