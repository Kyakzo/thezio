using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Thezio.Application.Abstractions.Persistence;
using Thezio.Application.Abstractions.Security;
using Thezio.Infrastructure.Persistence;
using Thezio.Infrastructure.Persistence.Repositories;
using Thezio.Infrastructure.Security;

namespace Thezio.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Default")
            ?? throw new InvalidOperationException("Connection string 'Default' is missing.");

        services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));
        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<AppDbContext>());

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IStudentRepository, StudentRepository>();
        services.AddScoped<IProfessorRepository, ProfessorRepository>();
        services.AddScoped<ITopicRepository, TopicRepository>();
        services.AddScoped<ITopicApplicationRepository, TopicApplicationRepository>();
        services.AddScoped<IAllocationRoundRepository, AllocationRoundRepository>();

        services.AddSingleton<IPasswordHasher, PasswordHasher>();
        services.AddScoped<DatabaseSeeder>();

        return services;
    }
}
