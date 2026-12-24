using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Thezio.Application.DTOs;
using Thezio.Application.Services.Interfaces;
using Thezio.Web.Infrastructure;

namespace Thezio.Web.Controllers;

[Authorize(Roles = Roles.Admin)]
public class UsersController : AppController
{
    private readonly IUserAdminService _users;

    public UsersController(IUserAdminService users)
    {
        _users = users;
    }

    public async Task<IActionResult> Index(CancellationToken ct) => View(await _users.ListAsync(ct));

    [HttpGet]
    public IActionResult Create() => View(new UserFormDto());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(UserFormDto dto, CancellationToken ct)
    {
        if (!ModelState.IsValid) return View(dto);

        var result = await _users.CreateAsync(dto, ct);
        if (AddErrors(result)) return View(dto);

        Flash("User created.");
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var dto = await _users.GetForEditAsync(id, ct);
        return dto is null ? NotFound() : View(dto);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, UserFormDto dto, CancellationToken ct)
    {
        dto.Id = id;
        if (!ModelState.IsValid) return View(dto);

        var result = await _users.UpdateAsync(dto, ct);
        if (AddErrors(result)) return View(dto);

        Flash("User updated.");
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var dto = await _users.GetForEditAsync(id, ct);
        return dto is null ? NotFound() : View(dto);
    }

    [HttpPost, ActionName(nameof(Delete)), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
    {
        var result = await _users.DeleteAsync(id, CurrentUserId, ct);
        if (result.Succeeded) Flash("User deleted.");
        else FlashError(result.Error!);
        return RedirectToAction(nameof(Index));
    }
}
