using CycleCare.Domain.Enums;

namespace CycleCare.Application.DTOs;

public record CreateCycleRequest(DateOnly StartDate, DateOnly? EndDate, string? Notes);

public record UpdateCycleRequest(DateOnly StartDate, DateOnly? EndDate, string? Notes);

public record CycleDto(
    Guid Id,
    DateOnly StartDate,
    DateOnly? EndDate,
    string? Notes,
    int? LengthInDays,
    IReadOnlyList<DailyLogDto> Logs);

public record CreateDailyLogRequest(
    DateOnly Date,
    FlowIntensity FlowIntensity,
    string? Mood,
    IReadOnlyList<Symptom>? Symptoms,
    string? Notes);

public record UpdateDailyLogRequest(
    DateOnly Date,
    FlowIntensity FlowIntensity,
    string? Mood,
    IReadOnlyList<Symptom>? Symptoms,
    string? Notes);

public record DailyLogDto(
    Guid Id,
    Guid CycleId,
    DateOnly Date,
    FlowIntensity FlowIntensity,
    string? Mood,
    IReadOnlyList<Symptom> Symptoms,
    string? Notes);
