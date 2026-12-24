using Microsoft.EntityFrameworkCore;
using Thezio.Application.Abstractions.Persistence;
using Thezio.Domain.Entities;

namespace Thezio.Infrastructure.Persistence.Repositories;

public class StudentRepository : IStudentRepository
{
    private readonly AppDbContext _context;

    public StudentRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<Student?> GetByIdAsync(int id, CancellationToken ct = default) =>
        _context.Students.Include(s => s.User).FirstOrDefaultAsync(s => s.Id == id, ct);

    public async Task<IReadOnlyList<Student>> ListAsync(CancellationToken ct = default) =>
        await _context.Students.AsNoTracking().Include(s => s.User).ToListAsync(ct);

    public Task<Student?> GetByUserIdAsync(int userId, CancellationToken ct = default) =>
        _context.Students.Include(s => s.User).FirstOrDefaultAsync(s => s.UserId == userId, ct);

    public Task<bool> StudentNumberExistsAsync(string studentNumber, int? excludeStudentId = null, CancellationToken ct = default) =>
        _context.Students.AnyAsync(s => s.StudentNumber == studentNumber && (excludeStudentId == null || s.Id != excludeStudentId), ct);
}
