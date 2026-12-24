using Thezio.Application.DTOs;

namespace Thezio.Web.ViewModels;

public class ErrorViewModel
{
    public string? RequestId { get; set; }
    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
}

public class HomeViewModel
{
    public MyAssignmentDto? MyAssignment { get; init; }
    public int ApplicationCount { get; init; }
    public int OpenTopicCount { get; init; }
}

public class TopicIndexViewModel
{
    public string? Search { get; init; }
    public string? Department { get; init; }
    public bool OnlyOpen { get; init; }
    public IReadOnlyList<string> Departments { get; init; } = [];
    public IReadOnlyList<TopicSummaryDto> Topics { get; init; } = [];
}

public class AllocationIndexViewModel
{
    public IReadOnlyList<AllocationRoundSummaryDto> Rounds { get; init; } = [];
    public IReadOnlyList<StrategyOptionDto> Strategies { get; init; } = [];
}

public class CreateRoundViewModel
{
    public CreateRoundDto Form { get; set; } = new();
    public IReadOnlyList<StrategyOptionDto> Strategies { get; set; } = [];
}
