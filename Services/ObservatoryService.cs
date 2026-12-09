using AstroBase.API.DTOs;
using AstroBase.API.Interfaces;

namespace AstroBase.API.Services;

public class ObservatoryService : IObservatoryService
{
    public Task<List<SpaceWeatherEventDto>> GetSpaceWeatherAlertsAsync(CancellationToken ct = default)
    {
        var events = new List<SpaceWeatherEventDto>
        {
            new()
            {
                EventId = "DONKI-CME-2024-001",
                EventType = "CME",
                SourceLocation = "NOAA AR 3664 (S18W32)",
                Intensity = "Halo CME // Speed 1,420 km/s",
                SpeedKmPerSec = 1420.0,
                AlertSeverity = "WARNING",
                ObservedTimeUtc = DateTime.UtcNow.AddHours(-2.5),
                EstimatedEarthImpact = "Severe G4 Geomagnetic Storm predicted within 24 hours. Transit time 28.5 hrs.",
                OperationalMitigation = "Stand down all scheduled EVAs. Orient Orion spacecraft heat shield toward Sun vector to maximize hydrogen shielding."
            },
            new()
            {
                EventId = "DONKI-FLR-2024-002",
                EventType = "FLR",
                SourceLocation = "NOAA AR 3664",
                Intensity = "X5.8 Solar Flare (Peak X-Ray Flux 5.8e-4 W/m2)",
                SpeedKmPerSec = 0.0,
                AlertSeverity = "CRITICAL",
                ObservedTimeUtc = DateTime.UtcNow.AddMinutes(-45),
                EstimatedEarthImpact = "Immediate R3 (Strong) High Frequency Radio Blackout on Earth sunlit side. Deep Space Network L-band margin degraded by 4.2 dB.",
                OperationalMitigation = "Switch ground telemetry to optical laser communications link (DSOC). Crew advisory issued."
            },
            new()
            {
                EventId = "DONKI-SEP-2024-003",
                EventType = "SEP",
                SourceLocation = "Interplanetary Magnetic Flux Tube",
                Intensity = "S2 (Moderate) Radiation Storm (>10 MeV Flux: 82 pfu)",
                SpeedKmPerSec = 22000.0,
                AlertSeverity = "CAUTION",
                ObservedTimeUtc = DateTime.UtcNow.AddHours(-1.2),
                EstimatedEarthImpact = "Polar cap absorption active. ISS orbital inclination crosses high-latitude entry zones.",
                OperationalMitigation = "Autonomous payload shutoff engaged on microgravity crystallography experiments to protect semiconductor sensors."
            },
            new()
            {
                EventId = "DONKI-GST-2024-004",
                EventType = "GST",
                SourceLocation = "Solar Wind High Speed Stream",
                Intensity = "Kp Index 7.3 (G3 Strong)",
                SpeedKmPerSec = 680.0,
                AlertSeverity = "ADVISORY",
                ObservedTimeUtc = DateTime.UtcNow.AddHours(-8.0),
                EstimatedEarthImpact = "Thermospheric density swell. ISS atmospheric orbital drag increased by 18%; re-boost burn adjusted by +4.2 m/s.",
                OperationalMitigation = "Flight Dynamics Officer updated orbital decay ephemeris."
            }
        };

        return Task.FromResult(events);
    }

    public Task<List<RadLabDosimetryDto>> GetRadiationDosimetryDataAsync(CancellationToken ct = default)
    {
        var data = new List<RadLabDosimetryDto>
        {
            new()
            {
                MeasurementId = "RAD-DOSTEL-01",
                Spacecraft = "ISS (Expedition 71)",
                ModuleName = "European Columbus Laboratory",
                DetectorName = "DOSTEL-2 (Silicon Semiconductor Telescope)",
                AbsorbedDoseRateMicroGyPerDay = 248.5,
                DoseEquivalentRateMicroSvPerDay = 582.4,
                ParticleFluxPerCm2Sec = 1.34,
                IsSouthAtlanticAnomaly = false,
                ShieldingDepthGramsCm2 = "14.8 g/cm2 Al-equivalent",
                TimestampUtc = DateTime.UtcNow.AddMinutes(-10)
            },
            new()
            {
                MeasurementId = "RAD-LIULIN-02",
                Spacecraft = "ISS (Expedition 71)",
                ModuleName = "Zvezda Service Module (Crew Quarters)",
                DetectorName = "Liulin-5 Energy Deposition Spectrometer",
                AbsorbedDoseRateMicroGyPerDay = 1120.0,
                DoseEquivalentRateMicroSvPerDay = 2950.0,
                ParticleFluxPerCm2Sec = 12.8,
                IsSouthAtlanticAnomaly = true,
                ShieldingDepthGramsCm2 = "18.5 g/cm2 (Water + Polyethylene Barrier)",
                TimestampUtc = DateTime.UtcNow.AddMinutes(-35)
            },
            new()
            {
                MeasurementId = "RAD-TEPC-03",
                Spacecraft = "ISS (Expedition 71)",
                ModuleName = "US Destiny Laboratory",
                DetectorName = "TEPC (Tissue Equivalent Proportional Counter)",
                AbsorbedDoseRateMicroGyPerDay = 295.2,
                DoseEquivalentRateMicroSvPerDay = 688.0,
                ParticleFluxPerCm2Sec = 1.55,
                IsSouthAtlanticAnomaly = false,
                ShieldingDepthGramsCm2 = "12.0 g/cm2 Al-equivalent",
                TimestampUtc = DateTime.UtcNow.AddHours(-1.5)
            },
            new()
            {
                MeasurementId = "RAD-LIDAL-04",
                Spacecraft = "ISS (Expedition 71)",
                ModuleName = "Columbus Starboard Wall",
                DetectorName = "LIDAL (Light Ion Detector for ALTEA)",
                AbsorbedDoseRateMicroGyPerDay = 310.8,
                DoseEquivalentRateMicroSvPerDay = 745.2,
                ParticleFluxPerCm2Sec = 1.72,
                IsSouthAtlanticAnomaly = false,
                ShieldingDepthGramsCm2 = "10.5 g/cm2 Al-equivalent",
                TimestampUtc = DateTime.UtcNow.AddHours(-3.0)
            }
        };

        return Task.FromResult(data);
    }

    public Task<List<MarsRoverPhotoDto>> GetMarsRoverPhotosAsync(string rover = "Perseverance", CancellationToken ct = default)
    {
        var photos = new List<MarsRoverPhotoDto>
        {
            new()
            {
                PhotoId = "PER-SOL-1142-MAST",
                RoverName = "Perseverance",
                Sol = 1142,
                CameraName = "MASTCAM_Z_RIGHT",
                EarthDate = "2024-05-18",
                ImageUrl = "https://mars.nasa.gov/mars2020-raw-images/pub/ods/surface/sol/01142/ids/edr/browse/MRZ_01142_0769450379_000FDR_N0370000MRZ001142000000_01J01.png",
                GeologicalTarget = "Neretva Vallis Ancient River Channel Outcrop",
                InstrumentDescription = "Stereoscopic multispectral camera revealing fluvial cross-bedding and iron-magnesium smectite clays."
            },
            new()
            {
                PhotoId = "PER-SOL-1120-NAVCAM",
                RoverName = "Perseverance",
                Sol = 1120,
                CameraName = "NAVCAM_LEFT",
                EarthDate = "2024-04-26",
                ImageUrl = "https://mars.nasa.gov/mars2020-raw-images/pub/ods/surface/sol/01120/ids/edr/browse/NLF_01120_0767493208_000FDR_N0360000AUT_04096_01J01.png",
                GeologicalTarget = "Bright Angel Carbonate & Silica Margin Formation",
                InstrumentDescription = "Navigational stereo camera used for hazard detection and autonomous drive waypoint planning."
            },
            new()
            {
                PhotoId = "CUR-SOL-4180-MAST",
                RoverName = "Curiosity",
                Sol = 4180,
                CameraName = "MASTCAM",
                EarthDate = "2024-05-10",
                ImageUrl = "https://mars.nasa.gov/msl-raw-images/msss/04180/mcam/4180MR1095900101600378C00_DXXX.jpg",
                GeologicalTarget = "Gediz Vallis Channel Ridge & Sulfate Unit",
                InstrumentDescription = "Mast-mounted 100mm telephoto lens imaging debris flows and ancient water surges on Mount Sharp."
            }
        };

        return Task.FromResult(photos);
    }

    public Task<List<MarsTrekSiteDto>> GetMarsTrekSitesAsync(CancellationToken ct = default)
    {
        var sites = new List<MarsTrekSiteDto>
        {
            new()
            {
                SiteId = "JEZERO_CRATER",
                Name = "Jezero Crater Paleolake & Delta",
                Latitude = 18.38,
                Longitude = 77.58,
                ElevationMeters = -2500,
                BasemapLayer = "Mars_MGS_MOLA_ClrShade_merge_global_463m",
                GeologicalSignificance = "3.7-billion-year-old river delta containing mudstones and carbonates with high biosignature preservation potential. NASA Mars 2020 landing site.",
                ElevationProfileUrl = "https://trek.nasa.gov/mars/"
            },
            new()
            {
                SiteId = "VALLES_MARINERIS",
                Name = "Valles Marineris (Coprates Chasma)",
                Latitude = -14.0,
                Longitude = -59.2,
                ElevationMeters = -7000,
                BasemapLayer = "Mars_Viking_MDIM21_ClrMosaic_global_232m",
                GeologicalSignificance = "Largest canyon system in solar system (4,000 km long, up to 7 km deep), exposing layered bedrock spanning billions of years of Martian crust history.",
                ElevationProfileUrl = "https://trek.nasa.gov/mars/"
            },
            new()
            {
                SiteId = "OLYMPUS_MONS",
                Name = "Olympus Mons Shield Volcano Caldera",
                Latitude = 18.65,
                Longitude = 226.2,
                ElevationMeters = 21287,
                BasemapLayer = "Mars_MGS_MOLA_ClrShade_merge_global_463m",
                GeologicalSignificance = "Tallest planetary mountain in solar system (21.3 km high). Caldera summit extends above 95% of Mars atmosphere, providing extreme low-pressure environment.",
                ElevationProfileUrl = "https://trek.nasa.gov/mars/"
            },
            new()
            {
                SiteId = "GALE_CRATER",
                Name = "Gale Crater & Aeolis Mons (Mount Sharp)",
                Latitude = -5.4,
                Longitude = 137.8,
                ElevationMeters = -4450,
                BasemapLayer = "Mars_MGS_MOLA_ClrShade_merge_global_463m",
                GeologicalSignificance = "154 km diameter crater containing a 5.5 km central mound of sedimentary layers recording the transition from habitable wet Mars to hyper-arid desert.",
                ElevationProfileUrl = "https://trek.nasa.gov/mars/"
            }
        };

        return Task.FromResult(sites);
    }

    public Task<CsaPracticalTrainingStateDto> GetPracticalTrainingStateAsync(CancellationToken ct = default)
    {
        var state = new CsaPracticalTrainingStateDto
        {
            CentrifugeGForce = 3.5,
            AgsmPacingStatus = "STRAINING",
            RoboticsArmJoint1AngleDeg = 15.0,
            RoboticsArmJoint2AngleDeg = 62.0,
            CanadarmGrappleLocked = true,
            VestibularDisorientationIndex = 22.0,
            HydroponicNutrientFlowLPerMin = 2.1,
            LedRedBlueRatio = 4.5,
            CompletedDrillsCount = 3,
            OverallReadinessScore = 91
        };

        return Task.FromResult(state);
    }

    public Task<SubmitPracticalTrainingResponseDto> EvaluatePracticalDrillAsync(SubmitPracticalTrainingRequestDto request, CancellationToken ct = default)
    {
        var res = new SubmitPracticalTrainingResponseDto();

        switch (request.StationType)
        {
            case "CENTRIFUGE":
                if (request.GLoadApplied > 6.0 && !request.AgsmEngaged)
                {
                    res.IsSuccess = false;
                    res.Score = 45;
                    res.PhysiologicalOutcome = "G-LOC (G-induced Loss of Consciousness) occurred at +6.2 Gz due to absent Anti-G Straining Maneuver. Cerebral blood perfusion halted.";
                    res.Feedback = "CSA Aviation Medicine Protocol: AGSM requires continuous leg/abdominal muscle tensing and rhythmic 3-second breathing cycles (grunt/hook maneuver).";
                }
                else
                {
                    res.IsSuccess = true;
                    res.Score = 94;
                    res.PhysiologicalOutcome = $"Nominal +{request.GLoadApplied} Gz sustained with optimal AGSM cadence. Mean arterial pressure maintained above 55 mmHg at head level.";
                    res.Feedback = "Excellent cardiovascular straining technique. Ready for launch ascent and ballistic re-entry acceleration.";
                    res.CertificationBadgesAwarded.Add("High-G Acceleration Certified (+6Gz)");
                }
                break;

            case "ROBOTICS":
                if (request.ArmAlignmentDeviationMm < 20.0)
                {
                    res.IsSuccess = true;
                    res.Score = 96;
                    res.PhysiologicalOutcome = $"Canadarm End Effector captured Flight Releasable Grapple Fixture (FRGF) with only {request.ArmAlignmentDeviationMm} mm offset.";
                    res.Feedback = "CSA Space Robotics Standard: High spatial precision achieved. Safe berthing of commercial resupply capsule achieved.";
                    res.CertificationBadgesAwarded.Add("Canadarm2 Operator Certified (CSA)");
                }
                else
                {
                    res.IsSuccess = false;
                    res.Score = 60;
                    res.PhysiologicalOutcome = $"Excessive capture deviation ({request.ArmAlignmentDeviationMm} mm). Grapple mechanism microswitches failed to latch.";
                    res.Feedback = "Re-align yaw and pitch vernier thruster coordinates before driving the snare motor.";
                }
                break;

            case "BIO_FOOD":
                if (request.LedFarRedRatio >= 1.0 && request.LedFarRedRatio <= 1.5)
                {
                    res.IsSuccess = true;
                    res.Score = 95;
                    res.PhysiologicalOutcome = "Optimal Photosynthetically Active Radiation (PAR) balance achieved. Microgreen biomass harvest increased by 28% with 100% vitamin retention.";
                    res.Feedback = "CSA Deep Space Food Challenge standard satisfied. Bioregenerative closed-loop life support confirmed.";
                    res.CertificationBadgesAwarded.Add("Space Agrotechnology Specialist");
                }
                else
                {
                    res.IsSuccess = true;
                    res.Score = 78;
                    res.PhysiologicalOutcome = "Sub-optimal photosynthetic yield. Chlorophyll synthesis stunted due to unbalanced Far-Red spectrum.";
                    res.Feedback = "Adjust LED spectrum to 4.5:1 Red-to-Blue ratio with 1.2 Far-Red enhancement for rapid space crops.";
                }
                break;

            default:
                res.IsSuccess = true;
                res.Score = 88;
                res.PhysiologicalOutcome = "Vestibular readaptation drill completed. Saccadic eye tracking and otolith balance stabilized.";
                res.Feedback = "Coriolis illusion suppressed. Visual-vestibular conflict index reduced below 20%.";
                res.CertificationBadgesAwarded.Add("Neurovestibular Conditioning Complete");
                break;
        }

        return Task.FromResult(res);
    }
}
