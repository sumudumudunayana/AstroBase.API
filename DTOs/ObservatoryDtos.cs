namespace AstroBase.API.DTOs;

public class SpaceWeatherEventDto
{
    public string EventId { get; set; } = Guid.NewGuid().ToString();
    public string EventType { get; set; } = "CME"; // CME, FLR, SEP, GST, IPS
    public string SourceLocation { get; set; } = "Active Region 3664";
    public string Intensity { get; set; } = "X3.8 Solar Flare";
    public double SpeedKmPerSec { get; set; } = 1250.0;
    public string AlertSeverity { get; set; } = "WARNING"; // NOMINAL, ADVISORY, CAUTION, WARNING, CRITICAL
    public DateTime ObservedTimeUtc { get; set; } = DateTime.UtcNow.AddHours(-3.5);
    public string EstimatedEarthImpact { get; set; } = "Moderate G3 Geomagnetic Storm Expected";
    public string OperationalMitigation { get; set; } = "ISS crew ordered to shelter in Service Module aft protective lockers during peak flux.";
}

public class RadLabDosimetryDto
{
    public string MeasurementId { get; set; } = Guid.NewGuid().ToString();
    public string Spacecraft { get; set; } = "ISS";
    public string ModuleName { get; set; } = "Columbus / Destiny";
    public string DetectorName { get; set; } = "DOSTEL / Liulin-5";
    public double AbsorbedDoseRateMicroGyPerDay { get; set; } = 285.4;
    public double DoseEquivalentRateMicroSvPerDay { get; set; } = 642.1;
    public double ParticleFluxPerCm2Sec { get; set; } = 1.48;
    public bool IsSouthAtlanticAnomaly { get; set; } = false;
    public string ShieldingDepthGramsCm2 { get; set; } = "15.0 g/cm2 (Water Equivalent)";
    public DateTime TimestampUtc { get; set; } = DateTime.UtcNow;
}

public class MarsRoverPhotoDto
{
    public string PhotoId { get; set; } = Guid.NewGuid().ToString();
    public string RoverName { get; set; } = "Perseverance";
    public int Sol { get; set; } = 1142;
    public string CameraName { get; set; } = "MASTCAM_Z_RIGHT";
    public string EarthDate { get; set; } = "2024-05-18";
    public string ImageUrl { get; set; } = "https://mars.nasa.gov/mars2020-raw-images/pub/ods/surface/sol/01142/ids/edr/browse/MRZ_01142_0769450379_000FDR_N0370000MRZ001142000000_01J01.png";
    public string GeologicalTarget { get; set; } = "Jezero Crater Neretva Vallis Delta Core";
    public string InstrumentDescription { get; set; } = "High-resolution multispectral stereoscopic panoramic camera system.";
}

public class MarsTrekSiteDto
{
    public string SiteId { get; set; } = "JEZERO_CRATER";
    public string Name { get; set; } = "Jezero Crater Ancient River Delta";
    public double Latitude { get; set; } = 18.38;
    public double Longitude { get; set; } = 77.58;
    public double ElevationMeters { get; set; } = -2500;
    public string BasemapLayer { get; set; } = "Mars_MGS_MOLA_ClrShade_merge_global_463m";
    public string GeologicalSignificance { get; set; } = "Ancient paleolake basin featuring well-preserved clay-rich sediments with high potential for biosignature preservation.";
    public string ElevationProfileUrl { get; set; } = "https://trek.nasa.gov/mars/";
}

public class CsaPracticalTrainingStateDto
{
    public string SessionId { get; set; } = Guid.NewGuid().ToString();
    public double CentrifugeGForce { get; set; } = 1.0;
    public string AgsmPacingStatus { get; set; } = "NOMINAL"; // NOMINAL, STRAINING, WARNING_GREYOUT, GLOC_OCCURRED
    public double RoboticsArmJoint1AngleDeg { get; set; } = 0.0;
    public double RoboticsArmJoint2AngleDeg { get; set; } = 45.0;
    public bool CanadarmGrappleLocked { get; set; } = false;
    public double VestibularDisorientationIndex { get; set; } = 15.0; // 0 to 100
    public double HydroponicNutrientFlowLPerMin { get; set; } = 1.8;
    public double LedRedBlueRatio { get; set; } = 4.2;
    public int CompletedDrillsCount { get; set; } = 2;
    public int OverallReadinessScore { get; set; } = 86;
}

public class SubmitPracticalTrainingRequestDto
{
    public string StationType { get; set; } = "CENTRIFUGE"; // CENTRIFUGE, ROBOTICS, VESTIBULAR, BIO_FOOD
    public double GLoadApplied { get; set; } = 4.5;
    public bool AgsmEngaged { get; set; } = true;
    public double ArmAlignmentDeviationMm { get; set; } = 12.0;
    public double LedFarRedRatio { get; set; } = 1.2;
    public int StrainingCadenceSeconds { get; set; } = 3;
}

public class SubmitPracticalTrainingResponseDto
{
    public bool IsSuccess { get; set; } = true;
    public int Score { get; set; } = 92;
    public string PhysiologicalOutcome { get; set; } = string.Empty;
    public string Feedback { get; set; } = string.Empty;
    public List<string> CertificationBadgesAwarded { get; set; } = new();
}
