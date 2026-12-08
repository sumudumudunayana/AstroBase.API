using System.Collections.Concurrent;
using AstroBase.API.Data;
using AstroBase.API.DTOs;
using AstroBase.API.Interfaces;
using AstroBase.API.Models;
using Microsoft.EntityFrameworkCore;

namespace AstroBase.API.Services;

public class EvaService : IEvaService
{
    private readonly ApplicationDbContext _context;

    // In-memory deterministic state per learner/scenario session
    private static readonly ConcurrentDictionary<string, SimulationSessionState> _sessions = new();

    public EvaService(ApplicationDbContext context)
    {
        _context = context;
    }

    private class SimulationSessionState
    {
        public double OxygenPercent { get; set; } = 98.5;
        public double BatteryPercent { get; set; } = 96.0;
        public double PosX { get; set; }
        public double PosY { get; set; }
        public double PosZ { get; set; }
        public bool IsTetherSecure { get; set; } = true;
        public string SelectedTool { get; set; } = string.Empty;
        public HashSet<string> CompletedObjectives { get; set; } = new();
        public List<string> SafetyViolations { get; set; } = new();
    }

    private static readonly List<EvaScenarioDto> Scenarios = new()
    {
        new EvaScenarioDto
        {
            ScenarioId = Guid.Parse("a1111111-1111-1111-1111-111111111111"),
            Title = "EVA Flight 01 – Quest Airlock Egress & SARJ Truss Inspection",
            Environment = "Low Earth Orbit (ISS Starboard Truss / Quest Joint Airlock)",
            Briefing = "You are EVA-1 (Lead Spacewalker). Your objective is to depressurize the Quest Crew Lock, open the thermal hatch, establish dual-tether restraint on the external slide wire, and navigate along the S0/S1 truss to inspect the Solar Alpha Rotary Joint (SARJ) trundle bearings for metallic debris.",
            EstimatedDurationMinutes = 45,
            MaxTetherLengthMeters = 15.0,
            Objectives = new List<string>
            {
                "Complete pre-breathe protocol and verify 29.6 kPa EMU suit pressure",
                "Verify safety tether primary D-ring and secondary waist hook attachment",
                "Ingress airlock thermal hatch and lock hatch safety brake",
                "Navigate along starboard handrail translation corridor without loose tethers",
                "Inspect SARJ trundle bearing face and record photographic telemetry",
                "Safely translate back to Quest Airlock before consumable margin drops below 80%"
            },
            RequiredTools = new List<string>
            {
                "Pistol Grip Tool (PGT) with 7/16 socket",
                "Retractable Equipment Tether (RET)",
                "EVA Inspection Mirror",
                "High-Definition Inspection Camera"
            },
            InitialConsumables = new EvaConsumablesDto
            {
                OxygenPercent = 100.0,
                BatteryPercent = 100.0,
                SuitPressureKpa = 29.6,
                Co2WashoutMmhg = 1.8,
                CoolingLoopTempC = 16.5
            }
        },
        new EvaScenarioDto
        {
            ScenarioId = Guid.Parse("a2222222-2222-2222-2222-222222222222"),
            Title = "EVA Flight 02 – Orbital Replacement Unit (ORU) Power Relay Swap",
            Environment = "Low Earth Orbit (Main Bus Switching Unit - MBSU Platform)",
            Briefing = "A critical Main Bus Switching Unit (MBSU-2) relay has suffered an internal open-circuit fault. Spacewalkers must retrieve the 120 kg spare Orbital Replacement Unit from the External Stowage Platform (ESP-2), transport it via manual handrail translation, unbolt the degraded unit using the Pistol Grip Tool at 24 ft-lbs torque, and seat the fresh unit.",
            EstimatedDurationMinutes = 60,
            MaxTetherLengthMeters = 18.0,
            Objectives = new List<string>
            {
                "Verify Articulated Portable Foot Restraint (APFR) ingress on Canadarm2",
                "Connect equipment tether to spare ORU handling bracket",
                "Unbolt 2x secondary H-bolts on degraded MBSU using PGT torque limiter",
                "Extract degraded unit and stow on temporary maintenance caddy",
                "Align guide pins and seat replacement ORU with audible locking latch",
                "Perform torque audit and confirm MCC power telemetry status"
            },
            RequiredTools = new List<string>
            {
                "Pistol Grip Tool (PGT) calibrated to 24 ft-lbs",
                "Adjustable Equipment Tether (AET)",
                "ORU Handling J-Hook Bar",
                "Torque Multiplier Drive Adapter"
            },
            InitialConsumables = new EvaConsumablesDto
            {
                OxygenPercent = 98.0,
                BatteryPercent = 97.0,
                SuitPressureKpa = 29.6,
                Co2WashoutMmhg = 1.9,
                CoolingLoopTempC = 17.0
            }
        }
    };

    public Task<List<EvaScenarioDto>> GetScenariosAsync(CancellationToken ct = default)
    {
        return Task.FromResult(Scenarios);
    }

    public Task<EvaScenarioDto?> GetScenarioByIdAsync(Guid scenarioId, CancellationToken ct = default)
    {
        var sc = Scenarios.FirstOrDefault(s => s.ScenarioId == scenarioId);
        return Task.FromResult(sc);
    }

    public Task<List<EvaChecklistItemDto>> GetScenarioChecklistAsync(Guid scenarioId, CancellationToken ct = default)
    {
        var checklist = new List<EvaChecklistItemDto>
        {
            new()
            {
                ItemId = "chk_prebreathe",
                Category = "PHYSIOLOGY",
                Title = "Denitrogenation Pre-Breathe Protocol",
                Description = "Confirm 100% O2 pre-breathe via masks (minimum 2 hours) or Camp-out protocol in Quest Airlock (10.2 psi overnight) to prevent Decompression Sickness (bends).",
                IsMandatory = true
            },
            new()
            {
                ItemId = "chk_suit_pressure",
                Category = "LIFE_SUPPORT",
                Title = "EMU Pressure Verification (29.6 kPa / 4.3 psi)",
                Description = "Verify EMU suit pressure regulator stabilizes at 29.6 kPa ± 0.7 kPa. Leak rate must be < 0.2 kPa/min over 60 seconds.",
                IsMandatory = true
            },
            new()
            {
                ItemId = "chk_plss_oxygen",
                Category = "CONSUMABLES",
                Title = "Primary & Secondary Oxygen Tank Fill",
                Description = "Verify Primary Life Support System (PLSS) O2 tank pressure > 5,800 kPa and Secondary Oxygen Pack (SOP) reserve > 40,000 kPa.",
                IsMandatory = true
            },
            new()
            {
                ItemId = "chk_comms_biometrics",
                Category = "AVIONICS",
                Title = "Air-to-Ground Comms & ECG Bio-Telemetry",
                Description = "Establish voice loop on Space-to-Ground 1 (S/G-1) and verify Houston MCC telemetry receiving real-time heart rate and metabolic expenditure.",
                IsMandatory = true
            },
            new()
            {
                ItemId = "chk_tether_inspection",
                Category = "SAFETY",
                Title = "Safety Tether Hook & Snubbing Dampener Audit",
                Description = "Visually inspect dual-locking gate carabiners, ensure no fraying on 55-foot braided steel cable, and confirm automatic recoil reel spring tension.",
                IsMandatory = true
            },
            new()
            {
                ItemId = "chk_tool_retention",
                Category = "TOOLS",
                Title = "Tool Caddy & Retractable Tether Verification",
                Description = "Ensure all carried tools (Pistol Grip Tool, socket caddies, cutters) are physically tethered to the Mini-Workstation (MWS) rings.",
                IsMandatory = true
            },
            new()
            {
                ItemId = "chk_airlock_depress",
                Category = "AIRLOCK",
                Title = "Quest Crew Lock Vacuum Depressurization",
                Description = "Depressurize Crew Lock to 34.5 kPa (5.0 psi), perform suit integrity leak check, then vent cabin residual gas to vacuum (0.0 kPa).",
                IsMandatory = true
            },
            new()
            {
                ItemId = "chk_gonogo_poll",
                Category = "COMMAND",
                Title = "Mission Control Center (MCC) GO / NO-GO Gate",
                Description = "Obtain formal affirmative GO poll from Flight Director (FLIGHT) and Extravehicular Officer (EVA) before rotating outer hatch unlatch handle.",
                IsMandatory = true
            }
        };

        return Task.FromResult(checklist);
    }

    public Task<EvaActionResponseDto> ProcessActionAsync(
        Guid scenarioId,
        Guid learnerId,
        EvaActionRequestDto request,
        CancellationToken ct = default)
    {
        var sessionKey = $"{scenarioId}_{learnerId}";
        var state = _sessions.GetOrAdd(sessionKey, _ => new SimulationSessionState());

        var response = new EvaActionResponseDto
        {
            Success = true,
            CurrentOxygenPercent = Math.Max(0, state.OxygenPercent),
            CurrentBatteryPercent = Math.Max(0, state.BatteryPercent),
            SafetyLevel = "NOMINAL"
        };

        switch (request.ActionType.ToUpperInvariant())
        {
            case "MOVE":
                state.PosX = request.PositionX ?? state.PosX;
                state.PosY = request.PositionY ?? state.PosY;
                state.PosZ = request.PositionZ ?? state.PosZ;

                // Deterministic distance calculation from airlock anchor (0, 0, 0)
                var distance = Math.Sqrt(state.PosX * state.PosX + state.PosY * state.PosY + state.PosZ * state.PosZ);
                response.CurrentTetherLengthMeters = Math.Round(distance, 2);
                response.TetherTensionNewtons = Math.Round(distance * 1.8 + 2.0, 1);

                // Consumables depletion (illustrative training rate)
                state.OxygenPercent -= 0.12;
                state.BatteryPercent -= 0.15;
                response.CurrentOxygenPercent = Math.Round(state.OxygenPercent, 1);
                response.CurrentBatteryPercent = Math.Round(state.BatteryPercent, 1);

                if (distance > 15.0)
                {
                    response.SafetyLevel = "CRITICAL_WARNING";
                    response.ActiveWarnings.Add("TETHER BOUNDARY VIOLATION: Current range exceeds 15.0m maximum rating. Risk of recoil spring rupture. Reverse translation immediately!");
                    state.SafetyViolations.Add($"Exceeded 15m tether limit (dist: {distance:F1}m)");
                }
                else if (distance > 12.0)
                {
                    response.SafetyLevel = "CAUTION";
                    response.ActiveWarnings.Add("APPROACHING MAXIMUM TETHER EXTENSION (80% Reel Limit).");
                }

                response.Message = $"Translation update: Coordinate ({state.PosX:F1}, {state.PosY:F1}, {state.PosZ:F1}). Tether length: {response.CurrentTetherLengthMeters}m.";
                break;

            case "ATTACH_TETHER":
                state.IsTetherSecure = true;
                state.CompletedObjectives.Add("Tether dual-point lock verified");
                response.Message = "Safety tether dual-locking gate securely clicked onto primary D-ring and translation slide wire.";
                break;

            case "SELECT_TOOL":
                state.SelectedTool = request.SelectedTool ?? "Pistol Grip Tool";
                state.CompletedObjectives.Add($"Tool selected and restrained: {state.SelectedTool}");
                response.Message = $"{state.SelectedTool} tethered to MWS harness and unholstered for work.";
                break;

            case "EXECUTE_REPAIR":
                var target = request.TargetObjectId ?? "Worksite Assembly";
                state.CompletedObjectives.Add($"Objective complete: {target}");
                state.OxygenPercent -= 0.3;
                state.BatteryPercent -= 0.4;
                response.Message = $"Successfully executed task on {target}. Alignment verified. Telemetry nominal.";
                break;

            case "RETURN_AIRLOCK":
                state.PosX = 0;
                state.PosY = 0;
                state.PosZ = 0;
                response.CurrentTetherLengthMeters = 0.5;
                state.CompletedObjectives.Add("Returned safely to Quest Airlock");
                response.IsMissionAccomplished = true;
                response.Message = "Astronaut successfully ingress Quest Equipment Lock. Outer hatch secured and pre-repress checks ready.";
                break;

            default:
                response.Message = $"Simulated action '{request.ActionType}' processed by mission control.";
                break;
        }

        response.CompletedObjectives = state.CompletedObjectives.ToList();
        return Task.FromResult(response);
    }

    public async Task<EvaCompleteResponseDto> CompleteScenarioAsync(
        Guid scenarioId,
        Guid learnerId,
        EvaCompleteRequestDto request,
        CancellationToken ct = default)
    {
        var sessionKey = $"{scenarioId}_{learnerId}";
        _sessions.TryGetValue(sessionKey, out var state);

        int score = 100;
        var violations = new List<string>(state?.SafetyViolations ?? new());
        var recs = new List<string>();

        // Checklist evaluation
        var requiredChecklist = (await GetScenarioChecklistAsync(scenarioId, ct)).Where(c => c.IsMandatory).Select(c => c.ItemId).ToHashSet();
        var verified = request.VerifiedChecklistItems.ToHashSet();

        foreach (var req in requiredChecklist)
        {
            if (!verified.Contains(req))
            {
                score -= 15;
                violations.Add($"Mandatory pre-EVA check missed: {req}");
                recs.Add($"Always verify all flight checklist items before depressurizing the airlock.");
            }
        }

        // Deduct for safety violations
        if (violations.Count > 0)
        {
            score -= violations.Count * 10;
        }

        score = Math.Clamp(score, 0, 100);
        bool isPassed = score >= 75;

        var debrief = isPassed
            ? "MISSION SUCCESSFUL. Excellent discipline observed. All mandatory pre-breathe, tether safety, and equipment restraint protocols were executed within flight director tolerances."
            : "MISSION INCOMPLETE / SAFETY HOLD. Critical procedures were omitted or tether safety limits were breached. Review the flight manual and debriefing recommendations before re-attempting.";

        // Persist evaluation attempt if lesson/exercise exists
        try
        {
            // Find corresponding practical exercise or record activity
            var studentId = learnerId != Guid.Empty ? learnerId : Guid.NewGuid();
            var exercise = await _context.PracticalExercises.FirstOrDefaultAsync(e => e.Title.Contains("EVA"), ct);

            if (exercise != null)
            {
                var attempt = new PracticalExerciseAttempt
                {
                    PracticalExerciseAttemptId = Guid.NewGuid(),
                    PracticalExerciseId = exercise.PracticalExerciseId,
                    LearnerId = studentId,
                    Score = score,
                    IsPassed = isPassed,
                    ActionHistory = System.Text.Json.JsonSerializer.Serialize(request),
                    Feedback = debrief,
                    AttemptedAt = DateTime.UtcNow
                };
                _context.PracticalExerciseAttempts.Add(attempt);
                await _context.SaveChangesAsync(ct);
            }
        }
        catch
        {
            // Non-blocking fallback for standalone test harnesses
        }

        return new EvaCompleteResponseDto
        {
            Score = score,
            IsPassed = isPassed,
            CertificationStatus = isPassed ? "EVA_QUALIFIED_OPERATOR" : "RETRAINING_REQUIRED",
            CompletedObjectives = request.CompletedTasks,
            SafetyViolations = violations,
            ImprovementRecommendations = recs,
            FlightDirectorDebrief = debrief
        };
    }

    private async Task contextSaveChangesAsync(CancellationToken ct)
    {
        await _context.SaveChangesAsync(ct);
    }
}
