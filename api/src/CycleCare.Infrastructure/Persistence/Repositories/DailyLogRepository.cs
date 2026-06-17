using CycleCare.Application.Interfaces;
using CycleCare.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CycleCare.Infrastructure.Persistence.Repositories;

public class DailyLogRepository : IDailyLogRepository
{
    private readonly AppDbContext _db;
    public DailyLogRepository(AppDbContext db) => _db = db;

    public Task<DailyLog?> GetByIdForUserAsync(Guid id, Guid userId, CancellationToken ct = default) =>
        _db.DailyLogs
            .Include(l => l.Cycle)
            .FirstOrDefaultAsync(l => l.Id == id && l.Cycle.UserId == userId, ct);

    public async Task AddAsync(DailyLog log, CancellationToken ct = default) =>
        await _db.DailyLogs.AddAsync(log, ct);

    public void Remove(DailyLog log) => _db.DailyLogs.Remove(log);
}
