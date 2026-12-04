using AstroBase.API.DTOs;

namespace AstroBase.API.Interfaces;

public interface IPlanetaryService
{
    Task<List<PlanetaryEnvironmentDto>> GetEnvironmentsAsync(CancellationToken ct = default);
    Task<List<PlanetaryMissionDto>> GetMissionsAsync(CancellationToken ct = default);
    Task<PlanetaryMissionDto?> GetMissionByIdAsync(Guid missionId, CancellationToken ct = default);
    Task<PlanetaryMissionDto> StartMissionAsync(Guid missionId, Guid learnerId, CancellationToken ct = default);
    Task<RoverActionResponseDto> ProcessRoverActionAsync(Guid missionId, Guid learnerId, RoverActionRequestDto request, CancellationToken ct = default);
    Task<SampleActionResponseDto> ProcessSampleActionAsync(Guid missionId, Guid learnerId, SampleActionRequestDto request, CancellationToken ct = default);
    Task<LandingSiteEvaluateResponseDto> EvaluateLandingSiteAsync(Guid missionId, Guid learnerId, LandingSiteEvaluateRequestDto request, CancellationToken ct = default);
    Task<PlanetaryMissionCompleteResponseDto> CompleteMissionAsync(Guid missionId, Guid learnerId, PlanetaryMissionCompleteRequestDto request, CancellationToken ct = default);
}
