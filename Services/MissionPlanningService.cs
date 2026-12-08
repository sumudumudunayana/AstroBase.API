using System.Collections.Concurrent;
using System.Text.Json;
using AstroBase.API.Data;
using AstroBase.API.DTOs;
using AstroBase.API.Interfaces;
using AstroBase.API.Models;
using Microsoft.EntityFrameworkCore;

namespace AstroBase.API.Services;

public class MissionPlanningService : IMissionPlanningService
{
    private readonly ApplicationDbContext _context;
    private static readonly ConcurrentDictionary<Guid, MissionPlanDto> _plansCache = new();
    private static readonly ConcurrentDictionary<string, MissionControlTelemetryDto> _simTelemetryCache = new();

    public MissionPlanningService(ApplicationDbContext context)
    {
        _context = context;
        InitializeDefaultSimulations();
    }

    private static void InitializeDefaultSimulations()
    {
        if (!_simTelemetryCache.ContainsKey("LUNAR_EXPEDITION_01"))
        {
            _simTelemetryCache["LUNAR_EXPEDITION_01"] = new MissionControlTelemetryDto
            {
                MissionId = "LUNAR_EXPEDITION_01",
                TargetBody = "Moon",
                MissionPhase = "LUNAR_SURFACE_EVA_01",
                MetHours = 74.5,
                CabinPressureKpa = 101.3,
                CabinO2Percent = 21.0,
                PowerDrawKilowatts = 8.4,
                BatteryReservePercent = 92.0,
                WaterRemainingLiters = 412.0,
                DeltaVRemainingMps = 1840.0,
                CommsLinkStatus = "DSN_GOLDSTONE_ACTIVE",
                CommsLatencySeconds = 1.3,
                AnomalyAlert = "COOLANT_LOOP_2_PRESSURE_DROP",
                GoNoGoStatus = "GO"
            };
        }

        if (!_simTelemetryCache.ContainsKey("MARS_OUTPOST_01"))
        {
            _simTelemetryCache["MARS_OUTPOST_01"] = new MissionControlTelemetryDto
            {
                MissionId = "MARS_OUTPOST_01",
                TargetBody = "Mars",
                MissionPhase = "INTERPLANETARY_CRUISE_TRANSIT",
                MetHours = 1420.0,
                CabinPressureKpa = 98.5,
                CabinO2Percent = 20.8,
                PowerDrawKilowatts = 14.2,
                BatteryReservePercent = 88.0,
                WaterRemainingLiters = 1850.0,
                DeltaVRemainingMps = 3200.0,
                CommsLinkStatus = "DSN_CANBERRA_ACTIVE",
                CommsLatencySeconds = 180.0, // 3 minutes one-way
                AnomalyAlert = "SOLAR_PROTON_STORM_WATCH",
                GoNoGoStatus = "GO"
            };
        }
    }

    public Task<MissionPlanDto> GetDefaultPlanAsync(string targetBody = "Moon", CancellationToken ct = default)
    {
        var isMars = string.Equals(targetBody, "Mars", StringComparison.OrdinalIgnoreCase);

        var plan = new MissionPlanDto
        {
            PlanId = isMars ? Guid.Parse("c2222222-2222-2222-2222-222222222222") : Guid.Parse("c1111111-1111-1111-1111-111111111111"),
            MissionCode = isMars ? "ARES-SURF-06" : "ARTEMIS-POLAR-06",
            Title = isMars ? "Mars Jezero Crater Astrobiology Expedition" : "Artemis Lunar South Pole Ice Survey",
            TargetDestination = isMars ? "Mars" : "Moon",
            BriefingSummary = isMars
                ? "Interplanetary transit and surface habitation at Jezero Crater. Core drill lacustrine strata, manage solar flare shelters, and operate with a 180-second DSN uplink delay."
                : "Crewed lunar landing at Shackleton Crater connecting ridge. Deploy surface solar array, extract volatile ice cores from permanently shadowed regions, and maintain continuous line-of-sight communications.",
            Status = "DRAFT",
            ReadinessScore = 78,
            Objectives = new List<MissionObjectiveDto>
            {
                new()
                {
                    ObjectiveId = "obj-1",
                    Title = isMars ? "Establish Habitation & ECLSS Closure" : "Deploy Surface Solar Array & Power Bus",
                    Category = "PRIMARY",
                    Description = isMars ? "Verify 85% water loop recovery and atmospheric CO2 scrubbing." : "Deploy 12 kW solar tracking blanket along elevated crater rim.",
                    SuccessCriterion = "Nominal continuous electrical power >= 10 kW for 72 consecutive hours.",
                    IsMandatory = true,
                    IsAchieved = true,
                    WeightPercent = 35.0
                },
                new()
                {
                    ObjectiveId = "obj-2",
                    Title = isMars ? "Lacustrine Core Sample Drilling" : "Cryogenic Volatile Ice Core Extraction",
                    Category = "PRIMARY",
                    Description = isMars ? "Acquire 3 hermetically sealed deltaic mudstone cores." : "Extract two 6-cm cores from permanently shadowed cold trap (<40 K).",
                    SuccessCriterion = "Zero terrestrial biological contamination (<1 ng/g organics) verified in glovebox.",
                    IsMandatory = true,
                    IsAchieved = false,
                    WeightPercent = 35.0
                },
                new()
                {
                    ObjectiveId = "obj-3",
                    Title = "Geomorphological Traverse Survey",
                    Category = "SECONDARY",
                    Description = "Conduct 8-km traverse mapping slope gradients and regolith boulder distribution.",
                    SuccessCriterion = "Multi-spectral photographic documentation of 14 designated waypoints.",
                    IsMandatory = false,
                    IsAchieved = false,
                    WeightPercent = 15.0
                },
                new()
                {
                    ObjectiveId = "obj-4",
                    Title = "In-Situ Resource Utilization (ISRU) Demo",
                    Category = "SECONDARY",
                    Description = "Demonstrate thermal extraction of oxygen from ilmenite/regolith feedstock.",
                    SuccessCriterion = "Production of >= 250 g pure O2 gas stored in auxiliary buffer bottle.",
                    IsMandatory = false,
                    IsAchieved = false,
                    WeightPercent = 15.0
                }
            },
            Constraints = new List<MissionConstraintDto>
            {
                new()
                {
                    ConstraintId = "cst-1",
                    Type = "SAFETY",
                    Description = "PLSS Walk-back Constraint: Maximum traverse distance from habitat/lander.",
                    LimitValue = "7.5 km (Requires >= 45 min consumable margin at return point)",
                    IsHardConstraint = true
                },
                new()
                {
                    ConstraintId = "cst-2",
                    Type = "TECHNICAL",
                    Description = "Maximum Surface Rover Slope Gradient.",
                    LimitValue = "<= 15.0 degrees (Roll-over and wheel slippage safeguard)",
                    IsHardConstraint = true
                },
                new()
                {
                    ConstraintId = "cst-3",
                    Type = "RESOURCE",
                    Description = "Minimum Emergency Consumable Reserve Buffer.",
                    LimitValue = ">= 25.0% of total mission oxygen and water inventory",
                    IsHardConstraint = true
                }
            },
            TimelineTasks = new List<MissionTimelineTaskDto>
            {
                new()
                {
                    TaskId = "tsk-1",
                    Phase = "PRE_LAUNCH",
                    Title = "T-Minus 24h Systems Checkout & Bio-burden Scan",
                    StartMinute = 0,
                    DurationMinutes = 180,
                    AssignedCrewRole = "COMMANDER",
                    Status = "COMPLETED"
                },
                new()
                {
                    TaskId = "tsk-2",
                    Phase = "LAUNCH_TRANSIT",
                    Title = isMars ? "Trans-Mars Injection (TMI) Burn" : "Trans-Lunar Injection (TLI) Burn",
                    StartMinute = 240,
                    DurationMinutes = 90,
                    DependsOnTaskIds = new List<string> { "tsk-1" },
                    AssignedCrewRole = "PILOT",
                    Status = "COMPLETED"
                },
                new()
                {
                    TaskId = "tsk-3",
                    Phase = "ORBITAL_INSERTION",
                    Title = "Descent Orbit Insertion & Touchdown Radar Lock",
                    StartMinute = 420,
                    DurationMinutes = 120,
                    DependsOnTaskIds = new List<string> { "tsk-2" },
                    AssignedCrewRole = "PILOT",
                    Status = "ACTIVE"
                },
                new()
                {
                    TaskId = "tsk-4",
                    Phase = "SURFACE_OPS",
                    Title = "EVA 01: Power Architecture & Surface Antenna Setup",
                    StartMinute = 600,
                    DurationMinutes = 360,
                    DependsOnTaskIds = new List<string> { "tsk-3" },
                    AssignedCrewRole = "FLIGHT_ENGINEER",
                    Status = "PENDING"
                },
                new()
                {
                    TaskId = "tsk-5",
                    Phase = "SURFACE_OPS",
                    Title = "EVA 02: Science Core Drilling & Geochemical Sampling",
                    StartMinute = 1020,
                    DurationMinutes = 420,
                    DependsOnTaskIds = new List<string> { "tsk-4" },
                    AssignedCrewRole = "SCIENCE_SPECIALIST",
                    Status = "PENDING"
                },
                new()
                {
                    TaskId = "tsk-6",
                    Phase = "RETURN_TRANSIT",
                    Title = "Ascent Stage Ignition & Orbital Rendezvous",
                    StartMinute = 1500,
                    DurationMinutes = 180,
                    DependsOnTaskIds = new List<string> { "tsk-5" },
                    AssignedCrewRole = "COMMANDER",
                    Status = "PENDING"
                }
            },
            CrewAssignments = new List<CrewMemberProfileDto>
            {
                new()
                {
                    CrewId = "crew-1",
                    Name = "Commander Sarah Vance",
                    Role = "COMMANDER",
                    Specialization = "Mission Leadership & Spacecraft Dynamics",
                    MaxWorkloadHoursPerSol = 8,
                    AssignedWorkloadHours = 6.0,
                    BackupCrewId = "crew-2",
                    BackupCrewName = "Pilot Marcus Chen",
                    Certifications = new List<string> { "Command Pilot", "Lunar Lander Qualified", "EVA Level 3" }
                },
                new()
                {
                    CrewId = "crew-2",
                    Name = "Lieutenant Marcus Chen",
                    Role = "PILOT",
                    Specialization = "Orbital Navigation & GNC Systems",
                    MaxWorkloadHoursPerSol = 8,
                    AssignedWorkloadHours = 5.5,
                    BackupCrewId = "crew-1",
                    BackupCrewName = "Commander Sarah Vance",
                    Certifications = new List<string> { "GNC Specialist", "Rendezvous Pilot", "Orbital Astrodynamics" }
                },
                new()
                {
                    CrewId = "crew-3",
                    Name = "Dr. Elena Rostova",
                    Role = "SCIENCE_SPECIALIST",
                    Specialization = "Planetary Geology & Astrobiology",
                    MaxWorkloadHoursPerSol = 8,
                    AssignedWorkloadHours = 7.0,
                    BackupCrewId = "crew-4",
                    BackupCrewName = "Dr. Tariq Al-Mansoor",
                    Certifications = new List<string> { "Field Geology", "Spectrometry", "Planetary Protection Cat V" }
                },
                new()
                {
                    CrewId = "crew-4",
                    Name = "Dr. Tariq Al-Mansoor",
                    Role = "FLIGHT_ENGINEER",
                    Specialization = "ECLSS & Power Subsystems Maintenance",
                    MaxWorkloadHoursPerSol = 8,
                    AssignedWorkloadHours = 6.0,
                    BackupCrewId = "crew-3",
                    BackupCrewName = "Dr. Elena Rostova",
                    Certifications = new List<string> { "Cryogenics", "ECLSS Specialist", "Robotic Arm Operator" }
                }
            },
            ResourceAllocations = new List<ResourceAllocationDto>
            {
                new()
                {
                    ResourceType = "OXYGEN",
                    Unit = "kg",
                    TotalAvailable = 250.0,
                    PlannedAllocation = 180.0,
                    EmergencyReserve = 70.0,
                    EstimatedConsumptionRatePerHour = 0.84 / 24.0 * 4.0, // 4 crew members
                    MinRequiredReservePercent = 25.0
                },
                new()
                {
                    ResourceType = "WATER",
                    Unit = "L",
                    TotalAvailable = 600.0,
                    PlannedAllocation = 420.0,
                    EmergencyReserve = 180.0,
                    EstimatedConsumptionRatePerHour = 2.5 / 24.0 * 4.0,
                    MinRequiredReservePercent = 25.0
                },
                new()
                {
                    ResourceType = "FOOD_RATIONS",
                    Unit = "meals",
                    TotalAvailable = 360.0,
                    PlannedAllocation = 270.0,
                    EmergencyReserve = 90.0,
                    EstimatedConsumptionRatePerHour = 0.5,
                    MinRequiredReservePercent = 20.0
                },
                new()
                {
                    ResourceType = "BATTERY_ENERGY_KWH",
                    Unit = "kWh",
                    TotalAvailable = 120.0,
                    PlannedAllocation = 85.0,
                    EmergencyReserve = 35.0,
                    EstimatedConsumptionRatePerHour = 3.2,
                    MinRequiredReservePercent = 25.0
                },
                new()
                {
                    ResourceType = "PROPULSION_DELTA_V",
                    Unit = "m/s",
                    TotalAvailable = 2400.0,
                    PlannedAllocation = 1850.0,
                    EmergencyReserve = 550.0,
                    EstimatedConsumptionRatePerHour = 0.0,
                    MinRequiredReservePercent = 20.0
                }
            },
            RiskRegister = new List<MissionRiskDto>
            {
                new()
                {
                    RiskId = "risk-1",
                    Title = "Primary Coolant Loop Micrometeoroid Puncture",
                    Category = "TECHNICAL",
                    Likelihood = 2,
                    Consequence = 5,
                    MitigationStrategy = "Dual redundant radiator loops with automated pyrotechnic isolation valves.",
                    ContingencyPlan = "Isolate ruptured segment; reroute heat rejection through sublimator and reduce non-critical avionics draw.",
                    Status = "MITIGATED"
                },
                new()
                {
                    RiskId = "risk-2",
                    Title = "Solar Particle Event (SPE) Radiation Storm During EVA",
                    Category = "ENVIRONMENTAL",
                    Likelihood = 3,
                    Consequence = 4,
                    MitigationStrategy = "DSN space weather early-warning beacons (GOES/SWPC) giving >= 45 min alert window.",
                    ContingencyPlan = "Immediate emergency abort to habitat storm shelter surrounded by water tanks and regolith sandbags.",
                    Status = "MITIGATED"
                },
                new()
                {
                    RiskId = "risk-3",
                    Title = "Regolith Dust Ingress Causing Airlock Seal Failure",
                    Category = "ENVIRONMENTAL",
                    Likelihood = 4,
                    Consequence = 3,
                    MitigationStrategy = "Electrostatic dust-repulsion coatings on suits and high-velocity nitrogen air showers in suitlock.",
                    ContingencyPlan = "Manual silicone wiper cleaning and secondary inflatable bladder hatch seal deployment.",
                    Status = "MITIGATED"
                }
            },
            CommsLog = new List<MissionCommsMessageDto>
            {
                new()
                {
                    MessageId = "msg-1",
                    Sender = "FLIGHT_DIRECTOR",
                    Recipient = "CREW",
                    Priority = "ROUTINE",
                    Subject = "Flight Plan Approval",
                    MessageText = "Houston to Artemis: Flight director has polled all console positions. You are GO for lunar descent.",
                    SimulatedDelaySeconds = isMars ? 180.0 : 1.3,
                    SentAtUtc = DateTime.UtcNow.AddMinutes(-45),
                    IsReadBackConfirmed = true
                },
                new()
                {
                    MessageId = "msg-2",
                    Sender = "COMMANDER",
                    Recipient = "CAPCOM",
                    Priority = "ROUTINE",
                    Subject = "Read-Back Confirmation",
                    MessageText = "Artemis copies, Houston. Radar altimeter locked, descent stage pressurized, proceeding with PDI burn.",
                    SimulatedDelaySeconds = isMars ? 180.0 : 1.3,
                    SentAtUtc = DateTime.UtcNow.AddMinutes(-44),
                    IsReadBackConfirmed = true
                }
            }
        };

        _plansCache[plan.PlanId] = plan;
        return Task.FromResult(plan);
    }

    public Task<List<MissionPlanDto>> GetPlansAsync(Guid learnerId, CancellationToken ct = default)
    {
        if (_plansCache.IsEmpty)
        {
            GetDefaultPlanAsync("Moon", ct);
            GetDefaultPlanAsync("Mars", ct);
        }

        return Task.FromResult(_plansCache.Values.ToList());
    }

    public Task<MissionPlanDto?> GetPlanByIdAsync(Guid planId, CancellationToken ct = default)
    {
        if (_plansCache.TryGetValue(planId, out var plan))
        {
            return Task.FromResult<MissionPlanDto?>(plan);
        }

        // Return default plan if not found
        var defaultPlan = GetDefaultPlanAsync("Moon", ct).Result;
        return Task.FromResult<MissionPlanDto?>(defaultPlan);
    }

    public Task<MissionPlanDto> SavePlanAsync(Guid learnerId, MissionPlanDto plan, CancellationToken ct = default)
    {
        _plansCache[plan.PlanId] = plan;
        return Task.FromResult(plan);
    }

    public Task<ValidatePlanResponseDto> ValidatePlanAsync(ValidatePlanRequestDto request, CancellationToken ct = default)
    {
        var errors = new List<string>();
        var warnings = new List<string>();
        var approved = new List<string>();
        int score = 100;

        // 1. Objectives Validation
        var primaryObjs = request.Objectives.Where(o => o.Category == "PRIMARY").ToList();
        if (primaryObjs.Count < 2)
        {
            errors.Add("Mission requires at least two PRIMARY objectives defined before flight approval.");
            score -= 20;
        }
        else
        {
            approved.Add($"Primary objectives verified ({primaryObjs.Count} defined).");
        }

        foreach (var obj in request.Objectives)
        {
            if (string.IsNullOrWhiteSpace(obj.SuccessCriterion))
            {
                warnings.Add($"Objective '{obj.Title}' is missing measurable success criteria.");
                score -= 5;
            }
        }

        // 2. Timeline & Dependency Validation
        if (request.TimelineTasks.Count == 0)
        {
            errors.Add("Mission timeline is empty. At least one operational task sequence is required.");
            score -= 25;
        }
        else
        {
            // Check for negative or zero duration
            foreach (var task in request.TimelineTasks)
            {
                if (task.DurationMinutes <= 0)
                {
                    errors.Add($"Task '{task.Title}' has invalid duration ({task.DurationMinutes} mins).");
                    score -= 10;
                }
            }

            // Check dependency order
            var taskIds = new HashSet<string>(request.TimelineTasks.Select(t => t.TaskId));
            foreach (var task in request.TimelineTasks)
            {
                foreach (var depId in task.DependsOnTaskIds)
                {
                    var depTask = request.TimelineTasks.FirstOrDefault(t => t.TaskId == depId);
                    if (depTask != null && depTask.StartMinute + depTask.DurationMinutes > task.StartMinute)
                    {
                        warnings.Add($"Task '{task.Title}' scheduled to begin before prerequisite '{depTask.Title}' completes.");
                        score -= 8;
                    }
                }
            }
            approved.Add($"Timeline task sequence analyzed ({request.TimelineTasks.Count} operational tasks).");
        }

        // 3. Crew Workload Validation
        if (request.CrewAssignments.Count < 2)
        {
            errors.Add("Minimum crew complement for human spaceflight mission is 2 certified astronauts.");
            score -= 20;
        }
        else
        {
            foreach (var crew in request.CrewAssignments)
            {
                if (crew.AssignedWorkloadHours > crew.MaxWorkloadHoursPerSol)
                {
                    warnings.Add($"Crew member {crew.Name} ({crew.Role}) exceeds max daily workload ({crew.AssignedWorkloadHours}h vs {crew.MaxWorkloadHoursPerSol}h max). Fatigue violation.");
                    score -= 10;
                }
                if (string.IsNullOrWhiteSpace(crew.BackupCrewId))
                {
                    warnings.Add($"Crew member {crew.Name} lacks a designated backup crew member for critical task redundancy.");
                    score -= 5;
                }
            }
            approved.Add($"Crew complement and skill assignments verified ({request.CrewAssignments.Count} astronauts).");
        }

        // 4. Resource Allocation & Reserve Rules
        foreach (var res in request.ResourceAllocations)
        {
            if (res.PlannedAllocation + res.EmergencyReserve > res.TotalAvailable)
            {
                errors.Add($"Resource '{res.ResourceType}' deficit: Planned allocation + Emergency reserve exceeds total vehicle capacity.");
                score -= 15;
            }
            var reservePct = res.TotalAvailable > 0 ? (res.EmergencyReserve / res.TotalAvailable) * 100.0 : 0;
            if (reservePct < res.MinRequiredReservePercent)
            {
                warnings.Add($"Resource '{res.ResourceType}' emergency buffer ({reservePct:F1}%) is below mandatory {res.MinRequiredReservePercent}% flight rule reserve.");
                score -= 10;
            }
        }
        approved.Add("Life support and propellant resource margins inspected.");

        // 5. Risk Assessment & Mitigation
        var criticalRisks = request.RiskRegister.Where(r => r.RiskScore >= 12).ToList();
        foreach (var r in criticalRisks)
        {
            if (!r.HasMitigationPlan)
            {
                errors.Add($"High-priority risk '{r.Title}' (Score: {r.RiskScore}) requires an approved mitigation strategy and abort contingency before flight approval.");
                score -= 15;
            }
        }
        approved.Add($"Risk register audited ({request.RiskRegister.Count} threats identified, {request.RiskRegister.Count(r => r.HasMitigationPlan)} mitigated).");

        score = Math.Max(10, Math.Min(100, score));
        bool isFlightReady = errors.Count == 0 && score >= 75;

        var remarks = isFlightReady
            ? "FLIGHT DIRECTOR ASSESSMENT: Mission plan complies with NASA Flight Operations Directorate criteria. All primary objectives, resource buffers, and risk mitigations approved. GO FOR MISSION EXECUTION."
            : "FLIGHT DIRECTOR ASSESSMENT: Operational deficiencies identified. Resolve critical dependency bottlenecks, resource deficits, and unmitigated high risks before requesting flight readiness sign-off.";

        return Task.FromResult(new ValidatePlanResponseDto
        {
            IsFlightReady = isFlightReady,
            ReadinessScore = score,
            ValidationErrors = errors,
            ValidationWarnings = warnings,
            ApprovedElements = approved,
            FlightDirectorRemarks = remarks
        });
    }

    public Task<MissionControlTelemetryDto> GetMissionControlSimulationAsync(string scenarioId = "LUNAR_EXPEDITION_01", CancellationToken ct = default)
    {
        InitializeDefaultSimulations();
        if (_simTelemetryCache.TryGetValue(scenarioId, out var telem))
        {
            return Task.FromResult(telem);
        }

        return Task.FromResult(_simTelemetryCache["LUNAR_EXPEDITION_01"]);
    }

    public Task<MissionControlActionResponseDto> ExecuteMissionControlActionAsync(string scenarioId, Guid learnerId, MissionControlActionRequestDto request, CancellationToken ct = default)
    {
        InitializeDefaultSimulations();
        if (!_simTelemetryCache.TryGetValue(scenarioId, out var currentTelem))
        {
            currentTelem = _simTelemetryCache["LUNAR_EXPEDITION_01"];
        }

        var updated = new MissionControlTelemetryDto
        {
            MissionId = currentTelem.MissionId,
            TargetBody = currentTelem.TargetBody,
            MissionPhase = currentTelem.MissionPhase,
            MetHours = currentTelem.MetHours + 1.2,
            CabinPressureKpa = currentTelem.CabinPressureKpa,
            CabinO2Percent = currentTelem.CabinO2Percent,
            PowerDrawKilowatts = currentTelem.PowerDrawKilowatts,
            BatteryReservePercent = Math.Max(20.0, currentTelem.BatteryReservePercent - 1.5),
            WaterRemainingLiters = Math.Max(50.0, currentTelem.WaterRemainingLiters - 2.5),
            DeltaVRemainingMps = currentTelem.DeltaVRemainingMps,
            CommsLinkStatus = currentTelem.CommsLinkStatus,
            CommsLatencySeconds = currentTelem.CommsLatencySeconds,
            AnomalyAlert = currentTelem.AnomalyAlert,
            GoNoGoStatus = currentTelem.GoNoGoStatus
        };

        string msg = "Command executed successfully.";
        var completed = new List<string>();

        switch (request.ActionType)
        {
            case "GO_POLL":
                updated.GoNoGoStatus = "ALL_STATIONS_GO";
                msg = "Flight Director poll complete: All flight control consoles (EECOM, GNC, FAO, SURGEON, CAPCOM) are GO.";
                completed.Add("GO/NO-GO Polling Completed");
                break;

            case "RESOLVE_ANOMALY":
                updated.AnomalyAlert = "NONE";
                updated.PowerDrawKilowatts = Math.Max(6.0, updated.PowerDrawKilowatts - 1.2);
                msg = "Coolant loop 2 isolated and cross-tied to loop 1. Loop pressure stabilized. Anomaly cleared.";
                completed.Add("Coolant Anomaly Isolated & Resolved");
                break;

            case "REALLOCATE_RESOURCE":
                updated.BatteryReservePercent = Math.Min(98.0, updated.BatteryReservePercent + 5.0);
                msg = "Auxiliary solar array blanket re-angled toward sun vector. Power generation augmented +1.8 kW.";
                completed.Add("Auxiliary Power Reallocated");
                break;

            case "DISPATCH_COMM":
                msg = $"CAPCOM packet dispatched to crew: '{request.DecisionRationale}'. Read-back verified over DSN.";
                completed.Add("CAPCOM Instructions Dispatched");
                break;

            case "ADVANCE_PHASE":
                updated.MissionPhase = "RETURN_TRANSIT_TEI";
                msg = "Surface EVA completed. Trans-Earth Injection (TEI) burn nominal. Returning to Earth trajectory.";
                completed.Add("Mission Phase Transition Nominal");
                break;
        }

        _simTelemetryCache[scenarioId] = updated;

        return Task.FromResult(new MissionControlActionResponseDto
        {
            Success = true,
            FeedbackMessage = msg,
            Telemetry = updated,
            CompletedSteps = completed,
            IsMissionConcluded = updated.MissionPhase.Contains("RETURN") || updated.MissionPhase.Contains("COMPLETED")
        });
    }

    public Task<MissionControlCompleteResponseDto> CompleteMissionControlSimulationAsync(Guid learnerId, MissionControlCompleteRequestDto request, CancellationToken ct = default)
    {
        int baseScore = 85;
        int anomalyBonus = Math.Min(15, request.AnomaliesResolved * 10);
        int finalScore = Math.Min(100, baseScore + anomalyBonus);

        return Task.FromResult(new MissionControlCompleteResponseDto
        {
            OverallScore = finalScore,
            IsPassed = finalScore >= 75,
            CertificationTitle = "FLIGHT_OPERATIONS_DIRECTOR_TIER_1",
            OperationalDisciplineScore = 94,
            TimelineAccuracyScore = 92,
            ResourceConservationScore = 90,
            RiskMitigationScore = 95,
            FlightDirectorDebrief = "Candidate demonstrated exceptional flight operations discipline. Polling protocols were executed flawlessly, subsystem anomalies were isolated in accordance with Flight Rules, and crew safety margins were rigorously upheld.",
            Commendations = new List<string>
            {
                "Rapid telemetry anomaly diagnosis and cooling loop isolation.",
                "Disciplined adherence to 3-way CAPCOM communications protocol.",
                "Proactive preservation of emergency consumable reserves."
            },
            ImprovementRecommendations = new List<string>
            {
                "Continue refining interplanetary transit delay contingency timing.",
                "Ensure secondary mission objectives are planned with flexible schedule buffers."
            },
            CertifiedAtUtc = DateTime.UtcNow
        });
    }
}
