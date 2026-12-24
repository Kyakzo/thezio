using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Thezio.Application.DTOs;
using Thezio.Application.Services.Interfaces;
using Thezio.Web.Infrastructure;
using Thezio.Web.ViewModels;

namespace Thezio.Web.Controllers;

[Authorize]
public class TopicsController : AppController
{
    private readonly ITopicQueryService _query;
    private readonly ITopicManagementService _management;

    public TopicsController(ITopicQueryService query, ITopicManagementService management)
    {
        _query = query;
        _management = management;
    }

    public async Task<IActionResult> Index(string? search, string? department, bool onlyOpen = true, CancellationToken ct = default)
    {
        var model = new TopicIndexViewModel
        {
            Search = search,
            Department = department,
            OnlyOpen = onlyOpen,
            Departments = await _query.ListDepartmentsAsync(ct),
            Topics = await _query.SearchAsync(new TopicFilterDto(search, department, onlyOpen), ct)
        };
        return View(model);
    }

    public async Task<IActionResult> Details(int id, CancellationToken ct)
    {
        var topic = await _query.GetDetailsAsync(id, ct);
        return topic is null ? NotFound() : View(topic);
    }

    [Authorize(Roles = Roles.ProfessorOrAdmin)]
    public async Task<IActionResult> Mine(CancellationToken ct) =>
        View(await _management.ListOwnAsync(CurrentActor, ct));

    [HttpGet, Authorize(Roles = Roles.Professor)]
    public IActionResult Create() => View(new TopicFormDto());

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = Roles.Professor)]
    public async Task<IActionResult> Create(TopicFormDto dto, CancellationToken ct)
    {
        if (!ModelState.IsValid) return View(dto);

        var result = await _management.CreateAsync(CurrentActor, dto, ct);
        if (AddErrors(result)) return View(dto);

        Flash("Topic created.");
        return RedirectToAction(nameof(Details), new { id = result.Value });
    }

    [HttpGet, Authorize(Roles = Roles.ProfessorOrAdmin)]
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var result = await _management.GetForEditAsync(CurrentActor, id, ct);
        if (!result.Succeeded)
        {
            FlashError(result.Error!);
            return RedirectToAction(nameof(Mine));
        }
        return View(result.Value);
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = Roles.ProfessorOrAdmin)]
    public async Task<IActionResult> Edit(int id, TopicFormDto dto, CancellationToken ct)
    {
        dto.Id = id;
        if (!ModelState.IsValid) return View(dto);

        var result = await _management.UpdateAsync(CurrentActor, dto, ct);
        if (AddErrors(result)) return View(dto);

        Flash("Topic updated.");
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpGet, Authorize(Roles = Roles.ProfessorOrAdmin)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var topic = await _query.GetDetailsAsync(id, ct);
        return topic is null ? NotFound() : View(topic);
    }

    [HttpPost, ActionName(nameof(Delete)), ValidateAntiForgeryToken, Authorize(Roles = Roles.ProfessorOrAdmin)]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
    {
        var result = await _management.DeleteAsync(CurrentActor, id, ct);
        if (result.Succeeded) Flash("Topic deleted.");
        else FlashError(result.Error!);
        return RedirectToAction(nameof(Mine));
    }
}
