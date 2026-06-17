using CycleCare.Application.DTOs;

namespace CycleCare.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken ct = default);
    Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken ct = default);
    Task<AuthResponse> RefreshAsync(RefreshRequest request, CancellationToken ct = default);
}

public interface ICycleService
{
    Task<IReadOnlyList<CycleDto>> GetCyclesAsync(CancellationToken ct = default);
    Task<CycleDto> GetCycleAsync(Guid id, CancellationToken ct = default);
    Task<CycleDto> CreateCycleAsync(CreateCycleRequest request, CancellationToken ct = default);
    Task<CycleDto> UpdateCycleAsync(Guid id, UpdateCycleRequest request, CancellationToken ct = default);
    Task DeleteCycleAsync(Guid id, CancellationToken ct = default);
}

public interface IDailyLogService
{
    Task<DailyLogDto> AddLogAsync(Guid cycleId, CreateDailyLogRequest request, CancellationToken ct = default);
    Task<DailyLogDto> UpdateLogAsync(Guid logId, UpdateDailyLogRequest request, CancellationToken ct = default);
    Task DeleteLogAsync(Guid logId, CancellationToken ct = default);
}

public interface IPredictionService
{
    Task<PredictionDto> GetPredictionAsync(CancellationToken ct = default);
}

public interface IAccountService
{
    /// <summary>Right to erasure: deletes the user and all related data.</summary>
    Task DeleteAccountAsync(CancellationToken ct = default);
}
