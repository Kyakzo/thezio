using Microsoft.Extensions.DependencyInjection;
using Thezio.Application.Matching;
using Thezio.Application.Matching.Strategies;
using Thezio.Application.Services;
using Thezio.Application.Services.Interfaces;

namespace Thezio.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ITopicQueryService, TopicQueryService>();
        services.AddScoped<ITopicManagementService, TopicManagementService>();
        services.AddScoped<IStudentApplicationService, StudentApplicationService>();
        services.AddScoped<IApplicationReviewService, ApplicationReviewService>();
        services.AddScoped<IUserAdminService, UserAdminService>();
        services.AddScoped<IAllocationService, AllocationService>();

        // Open/Closed: to add a new algorithm, write a class and add one line here.
        services.AddSingleton<IMatchingStrategy, FirstComeFirstServedStrategy>();
        services.AddSingleton<IMatchingStrategy, GradePriorityStrategy>();
        services.AddSingleton<IMatchingStrategy, StableMatchingStrategy>();
        services.AddSingleton<IMatchingStrategyProvider, MatchingStrategyProvider>();

        return services;
    }
}
