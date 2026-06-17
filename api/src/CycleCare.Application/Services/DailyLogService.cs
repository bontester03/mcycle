using CycleCare.Application.Common;
using CycleCare.Application.DTOs;
using CycleCare.Application.Interfaces;
using CycleCare.Domain.Entities;

namespace CycleCare.Application.Services;

public class DailyLogService : IDailyLogService
{
    private readonly ICycleRepository _cycles;
    private readonly IDailyLogRepository _logs;
    private readonly IUnitOfWork _uow;
    private readonly ICurrentUserService _currentUser;

    public DailyLogService(
        ICycleRepository cycles,
        IDailyLogRepository logs,
        IUnitOfWork uow,
        ICurrentUserService currentUser)
    {
        _cycles = cycles;
        _logs = logs;
        _uow = uow;
        _currentUser = currentUser;
    }

    public async Task<DailyLogDto> AddLogAsync(Guid cycleId, CreateDailyLogRequest request, CancellationToken ct = default)
    {
        var userId = _currentUser.GetRequiredUserId();
        var cycle = await _cycles.GetByIdForUserAsync(cycleId, userId, includeLogs: false, ct)
            ?? throw new NotFoundException("Cycle not found.");

        var log = new DailyLog
        {
            CycleId = cycle.Id,
            Date = request.Date,
            FlowIntensity = request.FlowIntensity,
            Mood = request.Mood,
            Symptoms = Mapping.CombineSymptoms(request.Symptoms),
            Notes = request.Notes
        };

        await _logs.AddAsync(log, ct);
        await _uow.SaveChangesAsync(ct);
        return log.ToDto();
    }

    public async Task<DailyLogDto> UpdateLogAsync(Guid logId, UpdateDailyLogRequest request, CancellationToken ct = default)
    {
        var userId = _currentUser.GetRequiredUserId();
        var log = await _logs.GetByIdForUserAsync(logId, userId, ct)
            ?? throw new NotFoundException("Log not found.");

        log.Date = request.Date;
        log.FlowIntensity = request.FlowIntensity;
        log.Mood = request.Mood;
        log.Symptoms = Mapping.CombineSymptoms(request.Symptoms);
        log.Notes = request.Notes;

        await _uow.SaveChangesAsync(ct);
        return log.ToDto();
    }

    public async Task DeleteLogAsync(Guid logId, CancellationToken ct = default)
    {
        var userId = _currentUser.GetRequiredUserId();
        var log = await _logs.GetByIdForUserAsync(logId, userId, ct)
            ?? throw new NotFoundException("Log not found.");

        _logs.Remove(log);
        await _uow.SaveChangesAsync(ct);
    }
}
