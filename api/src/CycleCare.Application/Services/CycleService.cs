using CycleCare.Application.Common;
using CycleCare.Application.DTOs;
using CycleCare.Application.Interfaces;
using CycleCare.Domain.Entities;

namespace CycleCare.Application.Services;

public class CycleService : ICycleService
{
    private readonly ICycleRepository _cycles;
    private readonly IUnitOfWork _uow;
    private readonly ICurrentUserService _currentUser;

    public CycleService(ICycleRepository cycles, IUnitOfWork uow, ICurrentUserService currentUser)
    {
        _cycles = cycles;
        _uow = uow;
        _currentUser = currentUser;
    }

    public async Task<IReadOnlyList<CycleDto>> GetCyclesAsync(CancellationToken ct = default)
    {
        var userId = _currentUser.GetRequiredUserId();
        var cycles = await _cycles.GetForUserAsync(userId, ct);
        return cycles.Select(c => c.ToDto()).ToList();
    }

    public async Task<CycleDto> GetCycleAsync(Guid id, CancellationToken ct = default)
    {
        var userId = _currentUser.GetRequiredUserId();
        var cycle = await _cycles.GetByIdForUserAsync(id, userId, includeLogs: true, ct)
            ?? throw new NotFoundException("Cycle not found.");
        return cycle.ToDto();
    }

    public async Task<CycleDto> CreateCycleAsync(CreateCycleRequest request, CancellationToken ct = default)
    {
        var userId = _currentUser.GetRequiredUserId();

        if (request.EndDate is { } end && end < request.StartDate)
            throw new ConflictException("End date cannot be before start date.");

        var cycle = new Cycle
        {
            UserId = userId,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            Notes = request.Notes
        };

        await _cycles.AddAsync(cycle, ct);
        await _uow.SaveChangesAsync(ct);
        return cycle.ToDto();
    }

    public async Task<CycleDto> UpdateCycleAsync(Guid id, UpdateCycleRequest request, CancellationToken ct = default)
    {
        var userId = _currentUser.GetRequiredUserId();
        var cycle = await _cycles.GetByIdForUserAsync(id, userId, includeLogs: true, ct)
            ?? throw new NotFoundException("Cycle not found.");

        if (request.EndDate is { } end && end < request.StartDate)
            throw new ConflictException("End date cannot be before start date.");

        cycle.StartDate = request.StartDate;
        cycle.EndDate = request.EndDate;
        cycle.Notes = request.Notes;

        await _uow.SaveChangesAsync(ct);
        return cycle.ToDto();
    }

    public async Task DeleteCycleAsync(Guid id, CancellationToken ct = default)
    {
        var userId = _currentUser.GetRequiredUserId();
        var cycle = await _cycles.GetByIdForUserAsync(id, userId, includeLogs: false, ct)
            ?? throw new NotFoundException("Cycle not found.");

        _cycles.Remove(cycle);
        await _uow.SaveChangesAsync(ct);
    }
}
