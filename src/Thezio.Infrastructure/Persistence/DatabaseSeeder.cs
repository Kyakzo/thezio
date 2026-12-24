using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Thezio.Application.Abstractions.Security;
using Thezio.Domain.Entities;
using Thezio.Domain.Enums;

namespace Thezio.Infrastructure.Persistence;

/// Applies migrations (retrying while the database container starts) and inserts demo data once.
public class DatabaseSeeder
{
    public const string DemoPassword = "Parola123!";

    private readonly AppDbContext _context;
    private readonly IPasswordHasher _hasher;
    private readonly ILogger<DatabaseSeeder> _logger;

    public DatabaseSeeder(AppDbContext context, IPasswordHasher hasher, ILogger<DatabaseSeeder> logger)
    {
        _context = context;
        _hasher = hasher;
        _logger = logger;
    }

    public async Task MigrateAndSeedAsync(bool seedDemoData, CancellationToken ct = default)
    {
        for (var attempt = 1; ; attempt++)
        {
            try
            {
                await _context.Database.MigrateAsync(ct);
                break;
            }
            catch (Exception ex) when (attempt < 10)
            {
                _logger.LogWarning("Database not ready (attempt {Attempt}/10): {Message}", attempt, ex.Message);
                await Task.Delay(TimeSpan.FromSeconds(3), ct);
            }
        }

        if (!seedDemoData || await _context.Users.AnyAsync(ct)) return;

        _logger.LogInformation("Seeding demo data...");
        var hash = _hasher.Hash(DemoPassword);

        _context.Users.Add(new User { Email = "admin@thezio.local", FullName = "Secretariat Admin", Role = UserRole.Admin, PasswordHash = hash });

        var profIonescu = Professor("ana.ionescu@thezio.local", "Ana Ionescu", "Prof. dr. ing.", "Computer Science", hash);
        var profPopa = Professor("mihai.popa@thezio.local", "Mihai Popa", "Conf. dr. ing.", "Computer Science", hash);
        var profDumitru = Professor("elena.dumitru@thezio.local", "Elena Dumitru", "S.l. dr. ing.", "Automatic Control", hash);
        _context.Professors.AddRange(profIonescu, profPopa, profDumitru);

        var topics = new[]
        {
            Topic(profIonescu, "Microservice-based e-learning platform", "Design and implement a scalable e-learning platform split into microservices, with an API gateway and event-driven communication.", "C#, Docker, RabbitMQ", 2),
            Topic(profIonescu, "Static analysis tool for SOLID violations in C#", "Build a Roslyn analyzer that detects common SOLID violations (fat interfaces, god classes) and suggests refactorings.", "C#, Roslyn", 1),
            Topic(profPopa, "Real-time collaborative whiteboard", "A web whiteboard where several users draw at once, with conflict-free replicated data types (CRDTs) for synchronisation.", "TypeScript, WebSockets", 1),
            Topic(profPopa, "Energy-aware task scheduler for mobile devices", "Study and implement a scheduling policy that delays background tasks to save battery without hurting user experience.", "Kotlin, Android", 1),
            Topic(profDumitru, "PID auto-tuning with reinforcement learning", "Train an agent that tunes PID controller gains for a simulated DC motor and compare it with classic Ziegler-Nichols tuning.", "Python, MATLAB", 2),
            Topic(profDumitru, "Smart greenhouse monitoring dashboard", "IoT sensors report temperature and humidity; a web dashboard shows trends and raises alerts.", "C, MQTT, ASP.NET Core", 1)
        };
        _context.Topics.AddRange(topics);

        var students = new[]
        {
            Student("andrei.stan@stud.local", "Andrei Stan", "321CA01", "Computer Science", 9.45m, hash),
            Student("ioana.marin@stud.local", "Ioana Marin", "321CA02", "Computer Science", 9.80m, hash),
            Student("radu.tudor@stud.local", "Radu Tudor", "322CA03", "Computer Science", 8.10m, hash),
            Student("maria.enache@stud.local", "Maria Enache", "323AC04", "Automatic Control", 8.95m, hash),
            Student("vlad.georgescu@stud.local", "Vlad Georgescu", "324CA05", "Computer Science", 7.60m, hash),
            Student("diana.radu@stud.local", "Diana Radu", "325AC06", "Automatic Control", 9.10m, hash)
        };
        _context.Students.AddRange(students);

        var t0 = DateTime.UtcNow.AddDays(-7);
        void Apply(Student s, Topic t, int rank, int minutes, int? score = null) =>
            _context.Applications.Add(new TopicApplication
            {
                Student = s, Topic = t, PreferenceRank = rank, ProfessorScore = score, CreatedAt = t0.AddMinutes(minutes),
                Motivation = $"I am interested in \"{t.Title}\" because it matches the courses and personal projects I enjoyed most."
            });

        // Several students compete for the same popular topics, so the strategies give different results.
        Apply(students[0], topics[1], 1, 10, 9); Apply(students[0], topics[0], 2, 11, 8);
        Apply(students[1], topics[1], 1, 30, 7); Apply(students[1], topics[2], 2, 31, 9);
        Apply(students[2], topics[2], 1, 5, 10); Apply(students[2], topics[1], 2, 6, 6);
        Apply(students[3], topics[4], 1, 50, 8); Apply(students[3], topics[5], 2, 51);
        Apply(students[4], topics[0], 1, 1, 6); Apply(students[4], topics[3], 2, 2);
        Apply(students[5], topics[5], 1, 40, 9); Apply(students[5], topics[4], 2, 41, 7);

        await _context.SaveChangesAsync(ct);
        _logger.LogInformation("Demo data seeded. All demo accounts use the password {Password}", DemoPassword);
    }

    private static Professor Professor(string email, string name, string title, string department, string hash) => new()
    {
        Title = title,
        Department = department,
        User = new User { Email = email, FullName = name, Role = UserRole.Professor, PasswordHash = hash }
    };

    private static Student Student(string email, string name, string number, string specialization, decimal gpa, string hash) => new()
    {
        StudentNumber = number,
        Specialization = specialization,
        Gpa = gpa,
        User = new User { Email = email, FullName = name, Role = UserRole.Student, PasswordHash = hash }
    };

    private static Topic Topic(Professor p, string title, string description, string skills, int slots) => new()
    {
        Professor = p, Title = title, Description = description, RequiredSkills = skills, Slots = slots, Status = TopicStatus.Open
    };
}
