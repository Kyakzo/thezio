using Microsoft.AspNetCore.Mvc;
using Thezio.Application.Common;
using Thezio.Application.DTOs;
using Thezio.Web.Infrastructure;

namespace Thezio.Web.Controllers;

public abstract class AppController : Controller
{
    protected Actor CurrentActor => User.ToActor();
    protected int CurrentUserId => User.GetUserId();

    protected void Flash(string message) => TempData["Success"] = message;
    protected void FlashError(string message) => TempData["Error"] = message;
    
    protected bool AddErrors(ServiceResult result)
    {
        if (result.Succeeded) return false;
        ModelState.AddModelError(string.Empty, result.Error!);
        return true;
    }
}
