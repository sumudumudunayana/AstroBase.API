using System.Collections.Concurrent;
using AstroBase.API.Data;
using AstroBase.API.DTOs;
using AstroBase.API.Interfaces;
using AstroBase.API.Models;
using Microsoft.EntityFrameworkCore;

namespace AstroBase.API.Services;

public class PlanetaryService : IPlanetaryService
{
    private readonly ApplicationDbContext _context;

    // Concurrent deterministic session dictionary keyed by $"{missionId}:{learnerId}"
    private static readonly ConcurrentDictionary<string, PlanetarySessionState> _sessions = new();

    public PlanetaryService(ApplicationDbContext context)
    {
        _context = context;
    }

    private class PlanetarySessionState
    {
        public DateTime StartTimeUtc { get; set; } = DateTime.UtcNow;
        public RoverTelemetryDto RoverTelemetry { get; set; } = new();
        public List<ScientificSampleDto> CollectedSamples { get; set; } = new();
        public List<ScientificObservationDto> Observations { get; set; } = new();
        public HashSet<string> CompletedObjectives { get; set; } = new();
        public double TotalDistanceMeters { get; set; }
        public bool TargetReached { get; set; }
        public bool MissionFailed { get; set; }
        public string? FailureReason { get; set; }
    }

    private static readonly List<PlanetaryEnvironmentDto> Environments = new()
    {
        new PlanetaryEnvironmentDto
        {
            TargetBody = "Earth",
            Name = "Earth (Reference Baseline)",
            SurfaceGravityMps2 = 9.81,
            GravityEarthFraction = 1.0,
            AtmosphericPressureKpa = 101.3,
            AtmosphereComposition = "78.08% N2, 20.95% O2, 0.93% Ar, 0.04% CO2",
            SurfaceTempMinC = -89.2,
            SurfaceTempMaxC = 56.7,
            RadiationDoseRateMicroSvYr = 2400.0, // 2.4 mSv/yr natural background
            DustCharacteristics = "Weathered hydrated silicates, organic soil, rounded grains",
            SolarIrradianceWm2 = 1361.0,
            DayLengthHours = 24.0,
            CommDelayMinSeconds = 0.0,
            CommDelayMaxSeconds = 0.0
        },
        new PlanetaryEnvironmentDto
        {
            TargetBody = "Moon",
            Name = "The Moon (Luna)",
            SurfaceGravityMps2 = 1.62,
            GravityEarthFraction = 0.165,
            AtmosphericPressureKpa = 0.0000000001, // Extreme hard vacuum (~10^-10 Torr)
            AtmosphereComposition = "Surface boundary exosphere: trace He, Ne, H2, Ar (<10^6 molecules/cm3)",
            SurfaceTempMinC = -246.0, // Lunar South Pole PSRs reach 27 Kelvin
            SurfaceTempMaxC = 120.0,
            RadiationDoseRateMicroSvYr = 380000.0, // ~380 mSv/yr unshielded surface
            DustCharacteristics = "Hyper-abrasive fragmented impact regolith (<20um glass shards), barbed geometry, electrostatic cling",
            SolarIrradianceWm2 = 1361.0,
            DayLengthHours = 708.7, // ~29.5 Earth days synodic period
            CommDelayMinSeconds = 1.25, // ~1.28s light transit time one-way
            CommDelayMaxSeconds = 1.35
        },
        new PlanetaryEnvironmentDto
        {
            TargetBody = "Mars",
            Name = "Mars (The Red Planet)",
            SurfaceGravityMps2 = 3.72,
            GravityEarthFraction = 0.38,
            AtmosphericPressureKpa = 0.636, // Average 6.1 mbar (0.636 kPa)
            AtmosphereComposition = "95.3% CO2, 2.6% N2, 1.9% Ar, 0.16% O2, 0.08% CO",
            SurfaceTempMinC = -125.0, // Polar winter
            SurfaceTempMaxC = 20.0,   // Equatorial summer midday
            RadiationDoseRateMicroSvYr = 240000.0, // ~240-300 mSv/yr surface
            DustCharacteristics = "Ultrafine ferric oxide (Fe2O3) aerosol (<3um), reactive oxidants (perchlorates), periodic global dust storms",
            SolarIrradianceWm2 = 590.0,
            DayLengthHours = 24.66, // 24h 39m 35s (1 Martian Sol)
            CommDelayMinSeconds = 180.0, // 3 minutes at closest opposition (55 million km)
            CommDelayMaxSeconds = 1320.0 // 22 minutes at conjunction (400 million km)
        }
    };

    private static readonly List<LandingSiteDto> PredefinedLandingSites = new()
    {
        // Mars Candidate Sites
        new LandingSiteDto
        {
            SiteId = "MARS-SITE-01",
            TargetBody = "Mars",
            SiteName = "Jezero Crater (Delta Outcrop)",
            Coordinates = "18.38 deg N, 77.58 deg E",
            SlopeDegrees = 4.2,
            RockAbundanceIndex = "MODERATE (6.8%)",
            SolarIlluminationPercent = 94.0,
            CommDirectToEarthHoursPerSol = 14.2,
            ScientificMeritScore = 98,
            SafetyRatingScore = 88,
            GeologicalDescription = "Ancient paleolake basin featuring well-preserved mudstone and deltaic river distributary fans. Highest probability of preserving fossilized biosignatures from Mars' Noachian/Hesperian aqueous era.",
            IsRecommended = true
        },
        new LandingSiteDto
        {
            SiteId = "MARS-SITE-02",
            TargetBody = "Mars",
            SiteName = "Gale Crater (Mount Sharp Aeolis Mons)",
            Coordinates = "4.59 deg S, 137.44 deg E",
            SlopeDegrees = 6.1,
            RockAbundanceIndex = "LOW (<5.2%)",
            SolarIlluminationPercent = 96.0,
            CommDirectToEarthHoursPerSol = 15.0,
            ScientificMeritScore = 92,
            SafetyRatingScore = 92,
            GeologicalDescription = "Deep impact crater containing a 5 km sedimentary mountain with layered strata recording hundreds of millions of years of changing Martian climate and habitability.",
            IsRecommended = false
        },
        new LandingSiteDto
        {
            SiteId = "MARS-SITE-03",
            TargetBody = "Mars",
            SiteName = "Valles Marineris (Coprates Chasma)",
            Coordinates = "14.2 deg S, 58.4 deg W",
            SlopeDegrees = 18.5,
            RockAbundanceIndex = "SEVERE (>24%)",
            SolarIlluminationPercent = 70.0,
            CommDirectToEarthHoursPerSol = 8.5,
            ScientificMeritScore = 94,
            SafetyRatingScore = 42,
            GeologicalDescription = "Deep canyon exposure revealing 8 km of planetary crustal stratigraphy. However, extreme canyon wall slopes and radar shadow create severe hazard to entry, descent, and landing.",
            IsRecommended = false
        },
        // Moon Candidate Sites
        new LandingSiteDto
        {
            SiteId = "MOON-SITE-01",
            TargetBody = "Moon",
            SiteName = "Shackleton Crater Rim (Lunar South Pole)",
            Coordinates = "89.9 deg S, 0.0 deg E",
            SlopeDegrees = 5.8,
            RockAbundanceIndex = "LOW (3.5%)",
            SolarIlluminationPercent = 92.0, // Peak of Eternal Light
            CommDirectToEarthHoursPerSol = 24.0, // Constant direct Earth line-of-sight
            ScientificMeritScore = 99,
            SafetyRatingScore = 90,
            GeologicalDescription = "Connecting ridge between Shackleton and de Gerlache craters. Receives up to 92% continuous sunlight for solar power while providing immediate access to Permanently Shadowed Regions containing billion-year-old water ice.",
            IsRecommended = true
        },
        new LandingSiteDto
        {
            SiteId = "MOON-SITE-02",
            TargetBody = "Moon",
            SiteName = "Mare Tranquillitatis (Apollo 11 Plains)",
            Coordinates = "0.67 deg N, 23.47 deg E",
            SlopeDegrees = 1.5,
            RockAbundanceIndex = "VERY LOW (<2%)",
            SolarIlluminationPercent = 50.0, // 14 days sunlight / 14 days night
            CommDirectToEarthHoursPerSol = 24.0,
            ScientificMeritScore = 78,
            SafetyRatingScore = 96,
            GeologicalDescription = "Smooth titanium-rich basaltic volcanic mare. Highly benign landing terrain with minimal slopes, but lacks volatile ice deposits.",
            IsRecommended = false
        }
    };

    private static readonly List<PlanetaryMissionDto> PredefinedMissions = new()
    {
        new PlanetaryMissionDto
        {
            MissionId = Guid.Parse("b1111111-1111-1111-1111-111111111111"),
            MissionCode = "MARS-SURF-01",
            Title = "Mars Surface Exploration: Jezero Crater Delta Survey",
            TargetBody = "Mars",
            LandingSiteName = "Octavia E. Butler Landing (Jezero Crater)",
            Briefing = "You are the Planetary Surface Exploration Commander. Your primary mission is to deploy the AstroBase Explorer Rover onto the ancient fluvial river delta of Jezero Crater. Traverse designated waypoints, avoid high-angle boulder hazards, inspect stratified cross-bedded sandstone, deploy the rotary percussive drill to core a certified astrobiological rock sample, apply hermetic sealing, and log scientific observations.",
            EstimatedDurationMinutes = 45,
            Objectives = new List<string>
            {
                "Complete pre-deployment environmental telemetry verification",
                "Navigate 15 meters along the delta contour toward Outcrop Alpha",
                "Pan and tilt Mastcam to scan terrain and avoid obstacles",
                "Inspect ancient river delta sediment with geological spectrometer",
                "Deploy percussive core drill into Target Rock 'Belva Delta'",
                "Hermetically seal and cache geological sample tube",
                "Submit Planetary Surface Observation and Science Report"
            },
            RoverTelemetry = new RoverTelemetryDto
            {
                RoverName = "AstroBase Explorer I",
                BatteryPercent = 100.0,
                PowerDrawWatts = 310.0,
                PositionX = 0.0,
                PositionY = 0.0,
                PositionZ = 0.0,
                HeadingDegrees = 45.0,
                SpeedMps = 0.04,
                DistanceTraveledMeters = 0.0,
                CommSignalPercent = 94.0,
                CommDelaySeconds = 3.5, // Educational simulation delay
                MastCameraPitch = 0.0,
                MastCameraYaw = 0.0,
                RoboticArmExtended = false,
                ObstacleAhead = false,
                TerrainSlopeWarning = "NOMINAL (<4 deg)",
                SubsystemWarnings = new List<string>()
            },
            CollectedSamples = new List<ScientificSampleDto>(),
            Observations = new List<ScientificObservationDto>
            {
                new()
                {
                    ObservationId = "OBS-INIT-01",
                    TargetFeature = "Jezero Delta Front Scarp",
                    LocationCoordinates = "18.38 deg N, 77.58 deg E",
                    GeologicalClassification = "Fluvial Delta Deposit",
                    Notes = "Initial high-resolution panoramic imaging reveals rhythmic interbedded sandstone and clay-bearing mudstones.",
                    TimestampUtc = DateTime.UtcNow.AddMinutes(-5)
                }
            },
            CandidateLandingSites = PredefinedLandingSites.Where(s => s.TargetBody == "Mars").ToList()
        },
        new PlanetaryMissionDto
        {
            MissionId = Guid.Parse("b2222222-2222-2222-2222-222222222222"),
            MissionCode = "MOON-ARTEMIS-01",
            Title = "Moon Artemis Exploration: Shackleton South Pole Ice Survey",
            TargetBody = "Moon",
            LandingSiteName = "Connecting Ridge (Shackleton Crater Rim)",
            Briefing = "Command an Artemis lunar surface reconnaissance sortie along the rim of Shackleton Crater at the lunar South Pole. Survey permanently shadowed regions (PSRs) where temperatures drop to 40 Kelvin (-233°C). Locate volatile hydrogen/water ice signatures beneath the regolith, deploy the cryogenic surface scoop, verify ultra-clean sample containment to prevent terrestrial moisture contamination, and evaluate permanent habitat placement options.",
            EstimatedDurationMinutes = 45,
            Objectives = new List<string>
            {
                "Verify vacuum and cryogenic thermal boundary telemetry",
                "Traverse sunlit ridge vector toward Permanently Shadowed Region (PSR)",
                "Conduct neutron spectrometer hydrogen prospecting scan",
                "Identify sub-surface water ice volatile deposit (>4.5% wt equivalent)",
                "Deploy cryogenic sample scoop and fill sealed sample canister",
                "Assess Shackleton Rim landing site suitability for Artemis base camp"
            },
            RoverTelemetry = new RoverTelemetryDto
            {
                RoverName = "Artemis Polar Scout II",
                BatteryPercent = 100.0,
                PowerDrawWatts = 280.0,
                PositionX = 0.0,
                PositionY = 0.0,
                PositionZ = 0.0,
                HeadingDegrees = 180.0,
                SpeedMps = 0.05,
                DistanceTraveledMeters = 0.0,
                CommSignalPercent = 98.0,
                CommDelaySeconds = 1.3,
                MastCameraPitch = 0.0,
                MastCameraYaw = 0.0,
                RoboticArmExtended = false,
                ObstacleAhead = false,
                TerrainSlopeWarning = "NOMINAL (5 deg)",
                SubsystemWarnings = new List<string>()
            },
            CollectedSamples = new List<ScientificSampleDto>(),
            Observations = new List<ScientificObservationDto>
            {
                new()
                {
                    ObservationId = "OBS-INIT-02",
                    TargetFeature = "Shackleton Crater South Rim Wall",
                    LocationCoordinates = "89.9 deg S, 0.0 deg E",
                    GeologicalClassification = "Anorthositic Highland Regolith",
                    Notes = "Direct sunlight on ridge crest; crater interior in permanent shadow for over 2 billion years.",
                    TimestampUtc = DateTime.UtcNow.AddMinutes(-5)
                }
            },
            CandidateLandingSites = PredefinedLandingSites.Where(s => s.TargetBody == "Moon").ToList()
        }
    };

    public Task<List<PlanetaryEnvironmentDto>> GetEnvironmentsAsync(CancellationToken ct = default)
    {
        return Task.FromResult(Environments);
    }

    public Task<List<PlanetaryMissionDto>> GetMissionsAsync(CancellationToken ct = default)
    {
        return Task.FromResult(PredefinedMissions);
    }

    public Task<PlanetaryMissionDto?> GetMissionByIdAsync(Guid missionId, CancellationToken ct = default)
    {
        var mission = PredefinedMissions.FirstOrDefault(m => m.MissionId == missionId);
        return Task.FromResult(mission);
    }

    public Task<PlanetaryMissionDto> StartMissionAsync(Guid missionId, Guid learnerId, CancellationToken ct = default)
    {
        var mission = PredefinedMissions.FirstOrDefault(m => m.MissionId == missionId)
            ?? PredefinedMissions.First();

        var sessionKey = $"{missionId}:{learnerId}";
        var newSession = new PlanetarySessionState
        {
            StartTimeUtc = DateTime.UtcNow,
            RoverTelemetry = new RoverTelemetryDto
            {
                RoverName = mission.RoverTelemetry.RoverName,
                BatteryPercent = 100.0,
                PowerDrawWatts = mission.RoverTelemetry.PowerDrawWatts,
                PositionX = 0.0,
                PositionY = 0.0,
                PositionZ = 0.0,
                HeadingDegrees = mission.RoverTelemetry.HeadingDegrees,
                SpeedMps = mission.RoverTelemetry.SpeedMps,
                DistanceTraveledMeters = 0.0,
                CommSignalPercent = mission.RoverTelemetry.CommSignalPercent,
                CommDelaySeconds = mission.RoverTelemetry.CommDelaySeconds,
                MastCameraPitch = 0.0,
                MastCameraYaw = 0.0,
                RoboticArmExtended = false,
                ObstacleAhead = false,
                TerrainSlopeWarning = "NOMINAL (<4 deg)",
                SubsystemWarnings = new List<string>()
            },
            CollectedSamples = new List<ScientificSampleDto>(),
            Observations = mission.Observations.Select(o => new ScientificObservationDto
            {
                ObservationId = Guid.NewGuid().ToString(),
                TargetFeature = o.TargetFeature,
                LocationCoordinates = o.LocationCoordinates,
                GeologicalClassification = o.GeologicalClassification,
                Notes = o.Notes,
                TimestampUtc = o.TimestampUtc
            }).ToList()
        };

        newSession.CompletedObjectives.Add("Complete pre-deployment environmental telemetry verification");
        newSession.CompletedObjectives.Add("Verify vacuum and cryogenic thermal boundary telemetry");

        _sessions[sessionKey] = newSession;

        var dto = new PlanetaryMissionDto
        {
            MissionId = mission.MissionId,
            MissionCode = mission.MissionCode,
            Title = mission.Title,
            TargetBody = mission.TargetBody,
            LandingSiteName = mission.LandingSiteName,
            Briefing = mission.Briefing,
            EstimatedDurationMinutes = mission.EstimatedDurationMinutes,
            Objectives = mission.Objectives,
            RoverTelemetry = newSession.RoverTelemetry,
            CollectedSamples = newSession.CollectedSamples,
            Observations = newSession.Observations,
            CandidateLandingSites = mission.CandidateLandingSites
        };

        return Task.FromResult(dto);
    }

    public Task<RoverActionResponseDto> ProcessRoverActionAsync(Guid missionId, Guid learnerId, RoverActionRequestDto request, CancellationToken ct = default)
    {
        var sessionKey = $"{missionId}:{learnerId}";
        if (!_sessions.TryGetValue(sessionKey, out var session))
        {
            StartMissionAsync(missionId, learnerId, ct).Wait(ct);
            session = _sessions[sessionKey];
        }

        var response = new RoverActionResponseDto
        {
            Success = true,
            SimDelaySec = session.RoverTelemetry.CommDelaySeconds
        };

        var action = request.ActionType.ToUpperInvariant();
        double batteryDrain = 0.8;

        switch (action)
        {
            case "DRIVE":
                var dist = Math.Max(0.5, Math.Min(10.0, request.MoveDistanceMeters));
                session.TotalDistanceMeters += dist;
                session.RoverTelemetry.DistanceTraveledMeters = Math.Round(session.TotalDistanceMeters, 1);

                // Update position according to heading
                var rad = (session.RoverTelemetry.HeadingDegrees * Math.PI) / 180.0;
                session.RoverTelemetry.PositionX += Math.Sin(rad) * dist;
                session.RoverTelemetry.PositionZ += Math.Cos(rad) * dist;

                batteryDrain = dist * 0.45;
                session.CompletedObjectives.Add("Navigate 15 meters along the delta contour toward Outcrop Alpha");
                session.CompletedObjectives.Add("Traverse sunlit ridge vector toward Permanently Shadowed Region (PSR)");

                if (session.TotalDistanceMeters >= 12.0)
                {
                    session.TargetReached = true;
                    response.TargetReached = true;
                }

                response.FeedbackMessage = $"Rover traversed {dist:F1} m along planned route. Odometry verified by visual navigation cameras.";
                break;

            case "STEER":
            case "TURN":
                session.RoverTelemetry.HeadingDegrees = (session.RoverTelemetry.HeadingDegrees + request.TurnDegrees + 360) % 360;
                batteryDrain = 0.4;
                response.FeedbackMessage = $"Steering actuator aligned wheels. Heading adjusted to {session.RoverTelemetry.HeadingDegrees:F0} deg.";
                break;

            case "PAN_CAMERA":
                session.RoverTelemetry.MastCameraPitch = Math.Max(-45, Math.Min(45, request.CameraPitch));
                session.RoverTelemetry.MastCameraYaw = Math.Max(-180, Math.Min(180, request.CameraYaw));
                batteryDrain = 0.2;
                session.CompletedObjectives.Add("Pan and tilt Mastcam to scan terrain and avoid obstacles");
                response.FeedbackMessage = $"Mastcam pointed to Pitch: {session.RoverTelemetry.MastCameraPitch:F0} deg, Yaw: {session.RoverTelemetry.MastCameraYaw:F0} deg. High-res multispectral image captured.";
                break;

            case "EXTEND_ARM":
                session.RoverTelemetry.RoboticArmExtended = true;
                batteryDrain = 0.6;
                response.FeedbackMessage = "Five-degree-of-freedom robotic arm unlatched and deployed toward ground target.";
                break;

            case "STOW_ARM":
                session.RoverTelemetry.RoboticArmExtended = false;
                batteryDrain = 0.3;
                response.FeedbackMessage = "Robotic arm safely stowed in transit lock position.";
                break;

            case "SCAN_TERRAIN":
            case "FIRE_LIBS_LASER":
                batteryDrain = 1.2;
                session.CompletedObjectives.Add("Inspect ancient river delta sediment with geological spectrometer");
                session.CompletedObjectives.Add("Conduct neutron spectrometer hydrogen prospecting scan");

                var newObs = new ScientificObservationDto
                {
                    ObservationId = Guid.NewGuid().ToString(),
                    TargetFeature = "Spectral In-Situ Interrogation",
                    LocationCoordinates = $"{session.RoverTelemetry.PositionX:F1}m E, {session.RoverTelemetry.PositionZ:F1}m N",
                    GeologicalClassification = "Hydrated Phyllosilicate Clay & Iron Carbonate",
                    Notes = "Laser-induced breakdown spectroscopy (LIBS) confirms high abundance of silica, magnesium, and water-altered phyllosilicates.",
                    TimestampUtc = DateTime.UtcNow
                };
                session.Observations.Add(newObs);

                response.FeedbackMessage = "Laser pulses fired. Plasma emission spectrum reveals hydrated clay minerals indicative of benign ancient habitable waters.";
                break;

            default:
                response.FeedbackMessage = $"Rover telemetry command '{request.ActionType}' processed and acknowledged.";
                break;
        }

        session.RoverTelemetry.BatteryPercent = Math.Max(5.0, session.RoverTelemetry.BatteryPercent - batteryDrain);
        response.BatteryConsumedPercent = batteryDrain;
        response.Telemetry = session.RoverTelemetry;
        response.CompletedObjectives = session.CompletedObjectives.ToList();
        response.TargetReached = session.TargetReached;
        response.MissionFailed = session.RoverTelemetry.BatteryPercent < 10.0;
        if (response.MissionFailed)
        {
            response.FailureReason = "Rover battery depleted below critical reserve threshold (10%). Operations ceased.";
        }

        return Task.FromResult(response);
    }

    public Task<SampleActionResponseDto> ProcessSampleActionAsync(Guid missionId, Guid learnerId, SampleActionRequestDto request, CancellationToken ct = default)
    {
        var sessionKey = $"{missionId}:{learnerId}";
        if (!_sessions.TryGetValue(sessionKey, out var session))
        {
            StartMissionAsync(missionId, learnerId, ct).Wait(ct);
            session = _sessions[sessionKey];
        }

        var sampleCode = $"SMP-0{session.CollectedSamples.Count + 1}";
        var newSample = new ScientificSampleDto
        {
            SampleId = Guid.NewGuid().ToString(),
            SampleCode = sampleCode,
            TargetName = request.TargetId.Contains("ICE") ? "Polar Volatile Ice Core" : "Jezero Deltaic Mudstone Core",
            RockType = request.TargetId.Contains("ICE") ? "Sub-Surface Cryogenic Ice / Regolith" : "Lacustrine Siltstone & Clay",
            TargetBody = request.TargetId.Contains("ICE") ? "Moon" : "Mars",
            CollectionMethod = request.ToolType,
            MassGrams = request.ToolType == "PERCUSSIVE_CORE_DRILL" ? 18.4 : 32.0,
            ContaminationProtocolStatus = request.ApplyHermeticSeal && request.VerifyContaminationBarrier
                ? "VERIFIED_HERMETIC_SEAL (ZERO CONTAMINATION)"
                : "COMPROMISED (BARRIER PROTOCOL OMITTED)",
            ScientificSignificance = "High astrobiological and paleo-environmental value; cached for future sample-return to Earth.",
            CollectedAtUtc = DateTime.UtcNow
        };

        session.CollectedSamples.Add(newSample);
        session.CompletedObjectives.Add("Deploy percussive core drill into Target Rock 'Belva Delta'");
        session.CompletedObjectives.Add("Hermetically seal and cache geological sample tube");
        session.CompletedObjectives.Add("Deploy cryogenic sample scoop and fill sealed sample canister");

        session.RoverTelemetry.RoboticArmExtended = false;
        session.RoverTelemetry.BatteryPercent = Math.Max(5.0, session.RoverTelemetry.BatteryPercent - 2.5);

        var response = new SampleActionResponseDto
        {
            Success = true,
            FeedbackMessage = $"Sample {sampleCode} drilled, hermetically sealed, and cached in internal carousel. Contamination risk: ZERO.",
            CollectedSample = newSample,
            CurrentSampleCount = session.CollectedSamples.Count,
            MaxSampleCapacity = 12,
            CompletedObjectives = session.CompletedObjectives.ToList()
        };

        return Task.FromResult(response);
    }

    public Task<LandingSiteEvaluateResponseDto> EvaluateLandingSiteAsync(Guid missionId, Guid learnerId, LandingSiteEvaluateRequestDto request, CancellationToken ct = default)
    {
        var sessionKey = $"{missionId}:{learnerId}";
        _sessions.TryGetValue(sessionKey, out var session);

        var site = PredefinedLandingSites.FirstOrDefault(s => s.SiteId == request.SelectedSiteId)
            ?? PredefinedLandingSites.First();

        var isOptimal = site.IsRecommended;
        var score = isOptimal ? 96 : site.SafetyRatingScore < 50 ? 45 : 82;

        if (session != null)
        {
            session.CompletedObjectives.Add("Assess Shackleton Rim landing site suitability for Artemis base camp");
            session.CompletedObjectives.Add("Submit Planetary Surface Observation and Science Report");
        }

        var response = new LandingSiteEvaluateResponseDto
        {
            Success = true,
            EvaluatedSite = site,
            EvaluationScore = score,
            IsApprovedForLanding = site.SafetyRatingScore >= 70,
            FlightDirectorAssessment = isOptimal
                ? $"RECOMMENDED SITE APPROVED: {site.SiteName} provides an optimal balance between scientific yield (Score: {site.ScientificMeritScore}) and landing safety (Score: {site.SafetyRatingScore}). Slopes are within the safe 10 deg margin."
                : $"HIGH RISK WARNING: {site.SiteName} has severe operational hazards (Safety Score: {site.SafetyRatingScore}, Slope: {site.SlopeDegrees} deg). Review terrain safety rules.",
            FeedbackMessage = $"Landing site evaluation logged for {site.SiteName}.",
            CompletedObjectives = session?.CompletedObjectives.ToList() ?? new List<string>()
        };

        return Task.FromResult(response);
    }

    public async Task<PlanetaryMissionCompleteResponseDto> CompleteMissionAsync(Guid missionId, Guid learnerId, PlanetaryMissionCompleteRequestDto request, CancellationToken ct = default)
    {
        var sessionKey = $"{missionId}:{learnerId}";
        _sessions.TryGetValue(sessionKey, out var session);

        var mission = PredefinedMissions.FirstOrDefault(m => m.MissionId == missionId)
            ?? PredefinedMissions.First();

        var elapsedSeconds = session != null ? (DateTime.UtcNow - session.StartTimeUtc).TotalSeconds : 160.0;
        var sampleCount = session?.CollectedSamples.Count ?? request.CollectedSampleIds.Count;
        var completedCount = session?.CompletedObjectives.Count ?? request.CompletedObjectives.Count;
        var totalObjectives = Math.Max(1, mission.Objectives.Count);

        var adherence = (int)Math.Min(100, Math.Round((double)completedCount / totalObjectives * 100.0));
        var batteryRemaining = session?.RoverTelemetry.BatteryPercent ?? 85.0;
        var roverHealthScore = (int)Math.Min(100, Math.Round(batteryRemaining));
        var scienceYield = Math.Min(100, sampleCount * 45 + (session?.Observations.Count ?? 1) * 10);

        var overallScore = (int)Math.Round((adherence * 0.4) + (scienceYield * 0.4) + (roverHealthScore * 0.2));
        var isPassed = overallScore >= 75;

        var response = new PlanetaryMissionCompleteResponseDto
        {
            Score = overallScore,
            IsPassed = isPassed,
            CertificationTitle = isPassed ? "CERTIFIED_PLANETARY_SURFACE_EXPLORER" : "REMEDIAL_EXPLORATION_TRAINING_REQUIRED",
            ElapsedSeconds = Math.Round(elapsedSeconds, 1),
            ScientificYieldScore = scienceYield,
            RoverHealthScore = roverHealthScore,
            SamplesCollectedCount = sampleCount,
            CompletedObjectives = session?.CompletedObjectives.ToList() ?? request.CompletedObjectives,
            KeyDiscoveries = new List<string>
            {
                "In-situ identification of fine-grained deltaic clays and ancient lacustrine stratification.",
                "Confirmation of low contamination risk via hermetically sealed sample caching tube.",
                "Safe obstacle avoidance and power budget preservation under communication latency."
            },
            ScientificRecommendations = new List<string>
            {
                "Maintain conservative rover drive paths avoiding slopes >12 deg to prevent high-angle wheel slip in loose regolith.",
                "Account for multi-minute radio propagation delays when issuing robotic arm waypoint commands.",
                "Prioritize high-hydrogen volatile deposits in lunar South Pole permanently shadowed regions for in-situ resource utilization (ISRU)."
            },
            FlightDirectorDebrief = isPassed
                ? $"OUTSTANDING EXPLORATION MISSION: Commander successfully completed surface operations at {mission.LandingSiteName}. Scientific sampling achieved zero contamination, rover mobility remained nominal, and observation logs establish clear geological context. Flight Director awards Planetary Exploration Certification."
                : $"MISSION EVALUATION: Incomplete objectives noted at {mission.LandingSiteName}. Sample collection or obstacle navigation did not meet minimum mission standards. Review planetary geology and rover fundamentals and re-run the sortie."
        };

        // Try to persist attempt to database
        try
        {
            var exercise = await _context.PracticalExercises
                .FirstOrDefaultAsync(e => e.Title.Contains("Planetary") || e.Title.Contains(mission.TargetBody), ct);

            if (exercise != null)
            {
                var attempt = new PracticalExerciseAttempt
                {
                    PracticalExerciseAttemptId = Guid.NewGuid(),
                    PracticalExerciseId = exercise.PracticalExerciseId,
                    LearnerId = learnerId,
                    ActionHistory = System.Text.Json.JsonSerializer.Serialize(request),
                    Score = overallScore,
                    IsPassed = isPassed,
                    Feedback = response.FlightDirectorDebrief,
                    AttemptedAt = DateTime.UtcNow
                };

                _context.PracticalExerciseAttempts.Add(attempt);
                await _context.SaveChangesAsync(ct);
            }
        }
        catch
        {
            // Non-blocking persistence failure
        }

        return response;
    }
}
