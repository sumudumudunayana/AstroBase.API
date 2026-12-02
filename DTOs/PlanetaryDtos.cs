namespace AstroBase.API.DTOs;

public class PlanetaryEnvironmentDto
{
    public string TargetBody { get; set; } = "Mars"; // "Moon", "Mars", "Earth"
    public string Name { get; set; } = "Mars (Red Planet)";
    public double SurfaceGravityMps2 { get; set; } = 3.72; // Earth = 9.81, Moon = 1.62
    public double GravityEarthFraction { get; set; } = 0.38;
    public double AtmosphericPressureKpa { get; set; } = 0.636; // Moon = ~0, Earth = 101.3
    public string AtmosphereComposition { get; set; } = "95.3% CO2, 2.6% N2, 1.9% Ar, 0.13% O2";
    public double SurfaceTempMinC { get; set; } = -125.0;
    public double SurfaceTempMaxC { get; set; } = 20.0;
    public double RadiationDoseRateMicroSvYr { get; set; } = 240000.0; // ~240 mSv/yr on Mars surface
    public string DustCharacteristics { get; set; } = "Fine iron oxide aerosol particulates (<3um), electrostatic, toxic perchlorates";
    public double SolarIrradianceWm2 { get; set; } = 590.0; // Earth = 1361, Mars = ~590
    public double DayLengthHours { get; set; } = 24.66; // 1 Sol = 24h 39m 35s
    public double CommDelayMinSeconds { get; set; } = 180.0; // 3 to 22 mins one-way for Mars
    public double CommDelayMaxSeconds { get; set; } = 1320.0;
}

public class PlanetaryMissionDto
{
    public Guid MissionId { get; set; }
    public string MissionCode { get; set; } = "MARS-SURF-01";
    public string Title { get; set; } = "Jezero Crater Delta Surface Exploration";
    public string TargetBody { get; set; } = "Mars";
    public string LandingSiteName { get; set; } = "Octavia E. Butler Landing (Jezero Crater)";
    public string Briefing { get; set; } = string.Empty;
    public int EstimatedDurationMinutes { get; set; } = 45;
    public List<string> Objectives { get; set; } = new();
    public RoverTelemetryDto RoverTelemetry { get; set; } = new();
    public List<ScientificSampleDto> CollectedSamples { get; set; } = new();
    public List<ScientificObservationDto> Observations { get; set; } = new();
    public List<LandingSiteDto> CandidateLandingSites { get; set; } = new();
}

public class RoverTelemetryDto
{
    public string RoverName { get; set; } = "AstroBase Explorer I";
    public double BatteryPercent { get; set; } = 98.5;
    public double PowerDrawWatts { get; set; } = 320.0;
    public double PositionX { get; set; } = 0.0;
    public double PositionY { get; set; } = 0.0;
    public double PositionZ { get; set; } = 0.0;
    public double HeadingDegrees { get; set; } = 45.0;
    public double SpeedMps { get; set; } = 0.04; // Typical planetary rover speed ~0.04 - 0.12 m/s
    public double DistanceTraveledMeters { get; set; } = 0.0;
    public double CommSignalPercent { get; set; } = 92.0;
    public double CommDelaySeconds { get; set; } = 3.5; // Illustrative training simulation latency
    public double MastCameraPitch { get; set; } = 0.0;
    public double MastCameraYaw { get; set; } = 0.0;
    public bool RoboticArmExtended { get; set; } = false;
    public bool ObstacleAhead { get; set; } = false;
    public string TerrainSlopeWarning { get; set; } = "NOMINAL (<5 deg)";
    public List<string> SubsystemWarnings { get; set; } = new();
}

public class ScientificSampleDto
{
    public string SampleId { get; set; } = Guid.NewGuid().ToString();
    public string SampleCode { get; set; } = "SMP-01";
    public string TargetName { get; set; } = "Belva Crater Delta Sandstone";
    public string RockType { get; set; } = "Sedimentary Deltaic Sandstone";
    public string TargetBody { get; set; } = "Mars";
    public string CollectionMethod { get; set; } = "PERCUSSIVE_CORE_DRILL"; // "SURFACE_SCOOP", "PERCUSSIVE_CORE_DRILL", "ROBOTIC_ARM_GRASP"
    public double MassGrams { get; set; } = 15.2;
    public string ContaminationProtocolStatus { get; set; } = "VERIFIED_HERMETIC_SEAL";
    public string ScientificSignificance { get; set; } = "High astrobiological potential; preservation of ancient lacustrine biosignatures.";
    public DateTime CollectedAtUtc { get; set; } = DateTime.UtcNow;
}

public class ScientificObservationDto
{
    public string ObservationId { get; set; } = Guid.NewGuid().ToString();
    public string TargetFeature { get; set; } = "Cross-Bedded Sandstone Outcrop";
    public string LocationCoordinates { get; set; } = "18.38 deg N, 77.58 deg E";
    public string GeologicalClassification { get; set; } = "Aqueous Fluvial Deposit";
    public string Notes { get; set; } = "Layered strata indicating multi-episodic ancient flowing water entering paleolake Jezero.";
    public DateTime TimestampUtc { get; set; } = DateTime.UtcNow;
}

public class LandingSiteDto
{
    public string SiteId { get; set; } = string.Empty;
    public string TargetBody { get; set; } = "Mars";
    public string SiteName { get; set; } = string.Empty;
    public string Coordinates { get; set; } = string.Empty;
    public double SlopeDegrees { get; set; } = 4.2;
    public string RockAbundanceIndex { get; set; } = "LOW (<7%)";
    public double SolarIlluminationPercent { get; set; } = 92.0;
    public double CommDirectToEarthHoursPerSol { get; set; } = 14.2;
    public int ScientificMeritScore { get; set; } = 95;
    public int SafetyRatingScore { get; set; } = 90;
    public string GeologicalDescription { get; set; } = string.Empty;
    public bool IsRecommended { get; set; } = false;
}

public class RoverActionRequestDto
{
    public string ActionType { get; set; } = "DRIVE"; // "DRIVE", "STEER", "PAN_CAMERA", "EXTEND_ARM", "STOW_ARM", "SCAN_TERRAIN", "FIRE_LIBS_LASER"
    public double MoveDistanceMeters { get; set; } = 2.0;
    public double TurnDegrees { get; set; } = 0.0;
    public double CameraPitch { get; set; } = 0.0;
    public double CameraYaw { get; set; } = 0.0;
    public string? TargetObjectId { get; set; }
    public Dictionary<string, string> Parameters { get; set; } = new();
}

public class RoverActionResponseDto
{
    public bool Success { get; set; }
    public string FeedbackMessage { get; set; } = string.Empty;
    public RoverTelemetryDto Telemetry { get; set; } = new();
    public double BatteryConsumedPercent { get; set; }
    public double LatencyBufferSeconds { get; set; }
    public double SimDelaySec { get; set; }
    public List<string> CompletedObjectives { get; set; } = new();
    public bool TargetReached { get; set; }
    public bool MissionFailed { get; set; }
    public string? FailureReason { get; set; }
}

public class SampleActionRequestDto
{
    public string TargetId { get; set; } = string.Empty;
    public string ToolType { get; set; } = "PERCUSSIVE_CORE_DRILL"; // "SURFACE_SCOOP", "PERCUSSIVE_CORE_DRILL", "ROBOTIC_ARM_GRASP"
    public string ContainerId { get; set; } = "TUBE-01";
    public bool ApplyHermeticSeal { get; set; } = true;
    public bool VerifyContaminationBarrier { get; set; } = true;
}

public class SampleActionResponseDto
{
    public bool Success { get; set; }
    public string FeedbackMessage { get; set; } = string.Empty;
    public ScientificSampleDto? CollectedSample { get; set; }
    public int CurrentSampleCount { get; set; }
    public int MaxSampleCapacity { get; set; } = 12;
    public List<string> CompletedObjectives { get; set; } = new();
}

public class LandingSiteEvaluateRequestDto
{
    public string SelectedSiteId { get; set; } = string.Empty;
    public int UserEvaluatedScientificScore { get; set; }
    public int UserEvaluatedSafetyScore { get; set; }
    public string JustificationRationale { get; set; } = string.Empty;
}

public class LandingSiteEvaluateResponseDto
{
    public bool Success { get; set; }
    public string FeedbackMessage { get; set; } = string.Empty;
    public LandingSiteDto EvaluatedSite { get; set; } = new();
    public int EvaluationScore { get; set; }
    public bool IsApprovedForLanding { get; set; }
    public string FlightDirectorAssessment { get; set; } = string.Empty;
    public List<string> CompletedObjectives { get; set; } = new();
}

public class PlanetaryMissionCompleteRequestDto
{
    public string TargetBody { get; set; } = "Mars";
    public List<string> CompletedObjectives { get; set; } = new();
    public List<string> CollectedSampleIds { get; set; } = new();
    public string FinalScienceReportSummary { get; set; } = string.Empty;
}

public class PlanetaryMissionCompleteResponseDto
{
    public int Score { get; set; }
    public bool IsPassed { get; set; }
    public string CertificationTitle { get; set; } = "CERTIFIED_PLANETARY_EXPLORER_TIER_1";
    public double ElapsedSeconds { get; set; }
    public int ScientificYieldScore { get; set; }
    public int RoverHealthScore { get; set; }
    public int SamplesCollectedCount { get; set; }
    public List<string> CompletedObjectives { get; set; } = new();
    public List<string> KeyDiscoveries { get; set; } = new();
    public List<string> ScientificRecommendations { get; set; } = new();
    public string FlightDirectorDebrief { get; set; } = string.Empty;
}
