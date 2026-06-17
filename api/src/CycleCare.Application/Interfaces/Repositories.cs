using CycleCare.Domain.Entities;

namespace CycleCare.Application.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<User?> GetByEmailAsync(string email, CancellationToken ct = default);
    Task<User?> GetByRefreshTokenHashAsync(string hash, CancellationToken ct = default);
    Task<bool> EmailExistsAsync(string email, CancellationToken ct = default);
    Task AddAsync(User user, CancellationToken ct = default);
    void Remove(User user);
}

public interface ICycleRepository
{
    Task<List<Cycle>> GetForUserAsync(Guid userId, CancellationToken ct = default);
    Task<Cycle?> GetByIdForUserAsync(Guid id, Guid userId, bool includeLogs = false, CancellationToken ct = default);
    Task AddAsync(Cycle cycle, CancellationToken ct = default);
    void Remove(Cycle cycle);
}

public interface IDailyLogRepository
{
    Task<DailyLog?> GetByIdForUserAsync(Guid id, Guid userId, CancellationToken ct = default);
    Task AddAsync(DailyLog log, CancellationToken ct = default);
    void Remove(DailyLog log);
}

public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
