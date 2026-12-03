using AstroBase.API.DTOs;

namespace AstroBase.API.Interfaces;

public interface IMissionPlanningService
{
    Task<MissionPlanDto> GetDefaultPlanAsync(string targetBody = "Moon", CancellationToken ct = default);
    Task<List<MissionPlanDto>> GetPlansAsync(Guid learnerId, CancellationToken ct = default);
    Task<MissionPlanDto?> GetPlanByIdAsync(Guid planId, CancellationToken ct = default);
    Task<MissionPlanDto> SavePlanAsync(Guid learnerId, MissionPlanDto plan, CancellationToken ct = default);
    Task<ValidatePlanResponseDto> ValidatePlanAsync(ValidatePlanRequestDto request, CancellationToken ct = default);
    Task<MissionControlTelemetryDto> GetMissionControlSimulationAsync(string scenarioId = "LUNAR_EXPEDITION_01", CancellationToken ct = default);
    Task<MissionControlActionResponseDto> ExecuteMissionControlActionAsync(string scenarioId, Guid learnerId, MissionControlActionRequestDto request, CancellationToken ct = default);
    Task<MissionControlCompleteResponseDto> CompleteMissionControlSimulationAsync(Guid learnerId, MissionControlCompleteRequestDto request, CancellationToken ct = default);
}
