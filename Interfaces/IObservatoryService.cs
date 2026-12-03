using AstroBase.API.DTOs;

namespace AstroBase.API.Interfaces;

public interface IObservatoryService
{
    Task<List<SpaceWeatherEventDto>> GetSpaceWeatherAlertsAsync(CancellationToken ct = default);
    Task<List<RadLabDosimetryDto>> GetRadiationDosimetryDataAsync(CancellationToken ct = default);
    Task<List<MarsRoverPhotoDto>> GetMarsRoverPhotosAsync(string rover = "Perseverance", CancellationToken ct = default);
    Task<List<MarsTrekSiteDto>> GetMarsTrekSitesAsync(CancellationToken ct = default);
    Task<CsaPracticalTrainingStateDto> GetPracticalTrainingStateAsync(CancellationToken ct = default);
    Task<SubmitPracticalTrainingResponseDto> EvaluatePracticalDrillAsync(SubmitPracticalTrainingRequestDto request, CancellationToken ct = default);
}
