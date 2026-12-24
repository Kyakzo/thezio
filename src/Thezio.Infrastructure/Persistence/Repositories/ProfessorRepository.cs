using Microsoft.EntityFrameworkCore;
using Thezio.Application.Abstractions.Persistence;
using Thezio.Domain.Entities;

namespace Thezio.Infrastructure.Persistence.Repositories;

public class ProfessorRepository : IProfessorRepository
{
    private readonly AppDbContext _context;

    public ProfessorRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<Professor?> GetByIdAsync(int id, CancellationToken ct = default) =>
        _context.Professors.Include(p => p.User).FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task<IReadOnlyList<Professor>> ListAsync(CancellationToken ct = default) =>
        await _context.Professors.AsNoTracking().Include(p => p.User).ToListAsync(ct);

    public Task<Professor?> GetByUserIdAsync(int userId, CancellationToken ct = default) =>
        _context.Professors.Include(p => p.User).FirstOrDefaultAsync(p => p.UserId == userId, ct);
}
