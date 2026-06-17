using CycleCare.Application.Interfaces;
using CycleCare.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CycleCare.Infrastructure.Persistence.Repositories;

public class CycleRepository : ICycleRepository
{
    private readonly AppDbContext _db;
    public CycleRepository(AppDbContext db) => _db = db;

    public async Task<List<Cycle>> GetForUserAsync(Guid userId, CancellationToken ct = default) =>
        await _db.Cycles
            .Where(c => c.UserId == userId)
            .Include(c => c.DailyLogs)
            .OrderByDescending(c => c.StartDate)
            .ToListAsync(ct);

    public async Task<Cycle?> GetByIdForUserAsync(Guid id, Guid userId, bool includeLogs = false, CancellationToken ct = default)
    {
        var query = _db.Cycles.Where(c => c.Id == id && c.UserId == userId);
        if (includeLogs) query = query.Include(c => c.DailyLogs);
        return await query.FirstOrDefaultAsync(ct);
    }

    public async Task AddAsync(Cycle cycle, CancellationToken ct = default) =>
        await _db.Cycles.AddAsync(cycle, ct);

    public void Remove(Cycle cycle) => _db.Cycles.Remove(cycle);
}
