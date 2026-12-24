using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Thezio.Application.DTOs;
using Thezio.Application.Services.Interfaces;
using Thezio.Web.Infrastructure;
using Thezio.Web.ViewModels;

namespace Thezio.Web.Controllers;

public class HomeController : AppController
{
    private readonly ITopicQueryService _topics;
    private readonly IStudentApplicationService _applications;

    public HomeController(ITopicQueryService topics, IStudentApplicationService applications)
    {
        _topics = topics;
        _applications = applications;
    }

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var open = await _topics.SearchAsync(new TopicFilterDto(null, null, true), ct);
        var model = new HomeViewModel { OpenTopicCount = open.Count };

        if (User.Identity?.IsAuthenticated == true && User.IsInRole(Roles.Student))
        {
            model = new HomeViewModel
            {
                OpenTopicCount = open.Count,
                ApplicationCount = (await _applications.ListMineAsync(CurrentUserId, ct)).Count,
                MyAssignment = await _applications.GetMyAssignmentAsync(CurrentUserId, ct)
            };
        }

        return View(model);
    }

    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() =>
        View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
