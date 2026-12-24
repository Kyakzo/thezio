using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Thezio.Application.DTOs;
using Thezio.Application.Services.Interfaces;
using Thezio.Web.Infrastructure;

namespace Thezio.Web.Controllers;

public class AccountController : AppController
{
    private readonly IAuthService _auth;

    public AccountController(IAuthService auth)
    {
        _auth = auth;
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View(new LoginDto());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginDto dto, string? returnUrl, CancellationToken ct)
    {
        ViewData["ReturnUrl"] = returnUrl;
        if (!ModelState.IsValid) return View(dto);

        var result = await _auth.LoginAsync(dto, ct);
        if (AddErrors(result)) return View(dto);

        await SignInAsync(result.Value!);
        return Url.IsLocalUrl(returnUrl) ? Redirect(returnUrl) : RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult Register() => View(new RegisterStudentDto());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterStudentDto dto, CancellationToken ct)
    {
        if (!ModelState.IsValid) return View(dto);

        var result = await _auth.RegisterStudentAsync(dto, ct);
        if (AddErrors(result)) return View(dto);

        await SignInAsync(result.Value!);
        Flash("Welcome! Your student account was created.");
        return RedirectToAction("Index", "Topics");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult AccessDenied() => View();

    private Task SignInAsync(AuthenticatedUserDto user) =>
        HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
            user.ToPrincipal(CookieAuthenticationDefaults.AuthenticationScheme));
}
