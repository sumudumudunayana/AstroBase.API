using System.Collections.Concurrent;
using AstroBase.API.Data;
using AstroBase.API.DTOs;
using AstroBase.API.Interfaces;
using AstroBase.API.Models;
using Microsoft.EntityFrameworkCore;

namespace AstroBase.API.Services;

public class EmergencyService : IEmergencyService
{
    private readonly ApplicationDbContext _context;

    // In-memory deterministic state per learner/scenario session
    private static readonly ConcurrentDictionary<string, EmergencySessionState> _sessions = new();

    public EmergencyService(ApplicationDbContext context)
    {
        _context = context;
    }

    private class EmergencySessionState
    {
        public DateTime StartTimeUtc { get; set; } = DateTime.UtcNow;
        public EmergencyEnvironmentDto Environment { get; set; } = new();
        public EmergencySystemStatusDto SystemStatus { get; set; } = new();
        public List<EmergencyCrewStatusDto> CrewStatus { get; set; } = new();
        public List<EmergencyCommMessageDto> CommHistory { get; set; } = new();
        public HashSet<string> CompletedObjectives { get; set; } = new();
        public List<string> SafetyViolations { get; set; } = new();
        public List<string> ActiveAlarms { get; set; } = new();
        public bool IsResolved { get; set; }
        public bool IsFailed { get; set; }
        public string? FailureReason { get; set; }
    }

    private static readonly List<EmergencyScenarioDto> PredefinedScenarios = new()
    {
        new EmergencyScenarioDto
        {
            ScenarioId = Guid.Parse("c1111111-1111-1111-1111-111111111111"),
            ScenarioCode = "EMERG-01",
            Title = "LAB 01 – Rapid Cabin Pressure Loss in Node 2 (Harmony)",
            EmergencyType = "PRESSURE_LOSS",
            Severity = "CRITICAL",
            Location = "Node 2 (Harmony) - Forward Hatch Flange",
            Briefing = "A high-velocity micrometeoroid has penetrated the outer skin of Module Node 2 (Harmony). Master Depress Alarm is sounding. Cabin pressure is falling rapidly at 1.8 kPa/min. The crew has approximately 180 seconds to silence the acoustic alarm, don Emergency Quick-Don Oxygen Masks, isolate the Node 2 hatch, and verify hull pressure stabilization before Time of Useful Consciousness (TUC) drops to hazardous levels.",
            EstimatedDurationMinutes = 20,
            TimeLimitSeconds = 300,
            Objectives = new List<string>
            {
                "Silence Master Alarm to establish clear voice communications",
                "Don Emergency Quick-Don Masks for all active crew",
                "Execute Module Depress localization check",
                "Isolate Node 2 Forward & Aft Bulkhead Hatches",
                "Verify Cabin Pressure stabilization above 75.0 kPa",
                "Report cabin integrity status to Houston CapCom"
            },
            AvailableActions = new List<string>
            {
                "SILENCE_ALARM",
                "DON_MASK",
                "LOCALIZE_LEAK",
                "SEAL_HATCH",
                "EQUALIZE_VALVES",
                "CONFIRM_PRESSURE_STABLE",
                "REPORT_STATUS"
            },
            Environment = new EmergencyEnvironmentDto
            {
                CabinPressureKpa = 89.2,
                OxygenPercent = 20.9,
                Co2PartialPressureMmhg = 2.4,
                TemperatureC = 19.8,
                SmokeObscurationPercent = 0.0,
                RadiationDoseRateMicroSvHr = 22.0,
                CompartmentIntegrity = "DECOMPRESSING",
                PressureTrend = "FALLING_FAST"
            },
            SystemStatus = new EmergencySystemStatusDto
            {
                MasterAlarmActive = true,
                MasterAlarmSilenced = false,
                VentilationActive = true,
                IsolationHatchClosed = false,
                WarningMessage = "RAPID DECOMPRESSION ALERT: P < 90.0 kPa (DELTA P: -1.8 kPa/min)"
            },
            CrewStatus = new List<EmergencyCrewStatusDto>
            {
                new() { CrewMemberId = "CRW-01", Name = "CDR Alex Vance", Role = "Commander", HeartRateBpm = 112, SpO2Percent = 94.0, MaskEquipped = false, Location = "Node 2", MedicalCondition = "ELEVATED_HEART_RATE" },
                new() { CrewMemberId = "CRW-02", Name = "FE-1 Elena Rostova", Role = "Flight Engineer", HeartRateBpm = 118, SpO2Percent = 93.5, MaskEquipped = false, Location = "Node 2", MedicalCondition = "ELEVATED_HEART_RATE" }
            },
            CommHistory = new List<EmergencyCommMessageDto>
            {
                new() { MessageId = "INIT-01", Sender = "AUTOMATED_SAFETY", Text = "WARNING: RAPID PRESSURE DECREASE IN NODE 2. ALL CREW EXECUTE EMERGENCY DEPRESS PROTOCOL.", TimestampUtc = DateTime.UtcNow.AddSeconds(-20) },
                new() { MessageId = "INIT-02", Sender = "CAPCOM", Text = "AstroBase, Houston on Space-to-Ground 1. We confirm rapid cabin delta-P telemetry. Don masks and isolate Node 2 immediately.", TimestampUtc = DateTime.UtcNow.AddSeconds(-10) }
            }
        },
        new EmergencyScenarioDto
        {
            ScenarioId = Guid.Parse("c2222222-2222-2222-2222-222222222222"),
            ScenarioCode = "EMERG-02",
            Title = "LAB 02 – High-Pressure Oxygen Distribution Manifold Leak",
            EmergencyType = "OXYGEN_LEAK",
            Severity = "CRITICAL",
            Location = "Destiny Laboratory - ECLSS Oxygen Generation Rack (OGA)",
            Briefing = "A high-pressure (13.8 MPa / 2000 psi) gaseous oxygen flex-line has developed an elastomeric seal failure inside the Destiny Laboratory OGA distribution rack. Ambient cabin oxygen concentration has spiked to 24.8% and is climbing. At >24.1% O2, cabin flammability increases exponentially. The crew must urgently isolate the high-pressure manifold shutoff valve, disable the OGA electrolyzer, purge the compartment with dry nitrogen, and bring cabin O2 back to safe nominal levels (20.9% - 21.5%).",
            EstimatedDurationMinutes = 20,
            TimeLimitSeconds = 300,
            Objectives = new List<string>
            {
                "Silence oxygen enrichment warning tone",
                "Disable OGA Electrolyzer Cell stack",
                "Actuate Primary O2 High-Pressure Manifold Isolation Valve",
                "Vent residual manifold gas to space vacuum",
                "Initiate Nitrogen dilution flow into Destiny Lab",
                "Verify Cabin O2 partial pressure drops below 23.5 kPa"
            },
            AvailableActions = new List<string>
            {
                "SILENCE_ALARM",
                "SHUTDOWN_OGA",
                "ISOLATE_O2_VALVE",
                "VENT_LINE_VACUUM",
                "INJECT_NITROGEN_DILUTION",
                "VERIFY_O2_SAFE"
            },
            Environment = new EmergencyEnvironmentDto
            {
                CabinPressureKpa = 104.5,
                OxygenPercent = 25.4,
                Co2PartialPressureMmhg = 2.1,
                TemperatureC = 23.2,
                SmokeObscurationPercent = 0.0,
                RadiationDoseRateMicroSvHr = 22.0,
                CompartmentIntegrity = "SEALED",
                PressureTrend = "STABLE"
            },
            SystemStatus = new EmergencySystemStatusDto
            {
                MasterAlarmActive = true,
                MasterAlarmSilenced = false,
                VentilationActive = true,
                WarningMessage = "OXYGEN ENRICHMENT WARNING: O2 > 24.1%. FLAMMABILITY HAZARD CRITICAL."
            },
            CrewStatus = new List<EmergencyCrewStatusDto>
            {
                new() { CrewMemberId = "CRW-01", Name = "CDR Alex Vance", Role = "Commander", HeartRateBpm = 98, SpO2Percent = 99.0, MaskEquipped = false, Location = "Destiny Lab", MedicalCondition = "NOMINAL" },
                new() { CrewMemberId = "CRW-03", Name = "FE-2 Marcus Thorne", Role = "Flight Engineer", HeartRateBpm = 104, SpO2Percent = 100.0, MaskEquipped = false, Location = "Destiny Lab", MedicalCondition = "NOMINAL" }
            },
            CommHistory = new List<EmergencyCommMessageDto>
            {
                new() { MessageId = "INIT-01", Sender = "AUTOMATED_SAFETY", Text = "ALARM: OXYGEN FRACTION EXCEEDS 24.1%. FIRE HAZARD ENHANCED.", TimestampUtc = DateTime.UtcNow.AddSeconds(-25) },
                new() { MessageId = "INIT-02", Sender = "CAPCOM", Text = "AstroBase, Houston. We see OGA manifold pressure decay and cabin O2 climbing. Close O2 isolation valve OGA-IV-01 immediately.", TimestampUtc = DateTime.UtcNow.AddSeconds(-12) }
            }
        },
        new EmergencyScenarioDto
        {
            ScenarioId = Guid.Parse("c3333333-3333-3333-3333-333333333333"),
            ScenarioCode = "EMERG-03",
            Title = "LAB 03 – Electrical Fire and Smoke in Destiny Avionics Rack",
            EmergencyType = "FIRE_SMOKE",
            Severity = "CRITICAL",
            Location = "Destiny Laboratory - Avionics Rack 3 (AR-3)",
            Briefing = "Optical smoke sensors in the Destiny Laboratory have detected rapid aerosol particulate accumulation (42% obscuration). Smoke is spreading into the central aisle due to active ventilation loops. In microgravity, flames do not rise due to lack of natural buoyancy, but ventilation fans feed oxygen directly to the combustion site. The crew must immediately don masks, shut down the module Inter-Module Ventilation (IMV) to starve the fire of oxygen, discharge the fine water mist / carbon dioxide fire extinguisher, and engage the emergency carbon and catalytic toxic atmosphere scrubber.",
            EstimatedDurationMinutes = 25,
            TimeLimitSeconds = 360,
            Objectives = new List<string>
            {
                "Silence fire klaxon and verify crew emergency mask donning",
                "Cut power to Avionics Rack AR-3 to eliminate ignition source",
                "Emergency shutdown of Inter-Module Ventilation (IMV) fans",
                "Deploy and discharge PFE (Portable Fire Extinguisher) into rack port",
                "Verify thermal extinction via infrared camera telemetry",
                "Engage Emergency Toxic Atmosphere Scrubber (ETAS) for CO/HCN scrub"
            },
            AvailableActions = new List<string>
            {
                "SILENCE_ALARM",
                "DON_MASK",
                "CUT_RACK_POWER",
                "SHUTDOWN_VENTILATION",
                "DISCHARGE_EXTINGUISHER",
                "VERIFY_THERMAL_EXTINCTION",
                "ENGAGE_TOXIC_SCRUBBER"
            },
            Environment = new EmergencyEnvironmentDto
            {
                CabinPressureKpa = 101.3,
                OxygenPercent = 19.8,
                Co2PartialPressureMmhg = 4.2,
                TemperatureC = 34.6,
                SmokeObscurationPercent = 48.0,
                RadiationDoseRateMicroSvHr = 22.0,
                CompartmentIntegrity = "SEALED",
                PressureTrend = "STABLE"
            },
            SystemStatus = new EmergencySystemStatusDto
            {
                MasterAlarmActive = true,
                MasterAlarmSilenced = false,
                VentilationActive = true,
                FireExtinguisherDischarged = false,
                ToxicScrubberActive = false,
                WarningMessage = "FIRE DETECTION IN DESTINY AVIONICS BAY AR-3. SMOKE OBSCURATION 48%."
            },
            CrewStatus = new List<EmergencyCrewStatusDto>
            {
                new() { CrewMemberId = "CRW-01", Name = "CDR Alex Vance", Role = "Commander", HeartRateBpm = 126, SpO2Percent = 91.0, MaskEquipped = false, Location = "Destiny Lab", MedicalCondition = "SMOKE_INHALATION" },
                new() { CrewMemberId = "CRW-02", Name = "FE-1 Elena Rostova", Role = "Flight Engineer", HeartRateBpm = 114, SpO2Percent = 95.0, MaskEquipped = false, Location = "Node 1", MedicalCondition = "ELEVATED_HEART_RATE" }
            },
            CommHistory = new List<EmergencyCommMessageDto>
            {
                new() { MessageId = "INIT-01", Sender = "AUTOMATED_SAFETY", Text = "SMOKE DETECTED: DESTINY LAB RACK AR-3. HIGH PARTICULATE DENSITY.", TimestampUtc = DateTime.UtcNow.AddSeconds(-30) },
                new() { MessageId = "INIT-02", Sender = "CAPCOM", Text = "AstroBase, Houston. We see high current on Bus B followed by smoke alarms. Secure IMV fans and prepare PFE immediately.", TimestampUtc = DateTime.UtcNow.AddSeconds(-15) }
            }
        },
        new EmergencyScenarioDto
        {
            ScenarioId = Guid.Parse("c4444444-4444-4444-4444-444444444444"),
            ScenarioCode = "EMERG-04",
            Title = "LAB 04 – Extreme Solar Particle Event (SPE) Shielding Alert",
            EmergencyType = "RADIATION_EVENT",
            Severity = "WARNING",
            Location = "Spacecraft Habitat - Service Module Storm Shelter",
            Briefing = "Space Weather Prediction Center (SWPC) has issued a Class X9.2 solar flare alert accompanied by a rapid coronal mass ejection (CME). High-energy proton flux (>100 MeV) has begun impacting the station exterior. External radiation dose rate has surged from 22 uSv/hr to 3,450 uSv/hr. The crew has 45 minutes of advance warning before the main proton shockwave arrives. The crew must reconfigure the Central Habitat Storm Shelter, stack high-hydrogen water wall bladders and polyethylene cargo blocks, stow sensitive science payloads, and monitor personal electronic dosimeters.",
            EstimatedDurationMinutes = 20,
            TimeLimitSeconds = 300,
            Objectives = new List<string>
            {
                "Acknowledge Space Weather Advisory and notify all station crew",
                "Deploy hydrogen-rich water wall shielding around Service Module sleep stations",
                "Position polyethylene cargo containers along outer orbital hull vector",
                "Muster all 4 crew members inside designated Storm Shelter core",
                "Verify crew personal dosimeter telemetry remains < 50 mSv cumulative",
                "Conduct teleconference with Mission Control Radiation Health Officer"
            },
            AvailableActions = new List<string>
            {
                "ACKNOWLEDGE_ALERT",
                "DEPLOY_WATER_WALLS",
                "POSITION_POLYETHYLENE_CARGO",
                "MUSTER_CREW_STORM_SHELTER",
                "CALIBRATE_DOSIMETERS",
                "CONSULT_FLIGHT_SURGEON"
            },
            Environment = new EmergencyEnvironmentDto
            {
                CabinPressureKpa = 101.3,
                OxygenPercent = 20.9,
                Co2PartialPressureMmhg = 2.2,
                TemperatureC = 21.0,
                SmokeObscurationPercent = 0.0,
                RadiationDoseRateMicroSvHr = 3450.0,
                CompartmentIntegrity = "SEALED",
                PressureTrend = "STABLE"
            },
            SystemStatus = new EmergencySystemStatusDto
            {
                MasterAlarmActive = true,
                MasterAlarmSilenced = false,
                StormShelterConfigured = false,
                WarningMessage = "SOLAR PARTICLE EVENT LEVEL S4 DETECTED. EXTERNAL FLUX > 10,000 PFU."
            },
            CrewStatus = new List<EmergencyCrewStatusDto>
            {
                new() { CrewMemberId = "CRW-01", Name = "CDR Alex Vance", Role = "Commander", HeartRateBpm = 88, SpO2Percent = 98.0, MaskEquipped = false, Location = "Destiny", MedicalCondition = "NOMINAL" },
                new() { CrewMemberId = "CRW-02", Name = "FE-1 Elena Rostova", Role = "Flight Engineer", HeartRateBpm = 86, SpO2Percent = 98.0, MaskEquipped = false, Location = "Harmony", MedicalCondition = "NOMINAL" },
                new() { CrewMemberId = "CRW-03", Name = "FE-2 Marcus Thorne", Role = "Flight Engineer", HeartRateBpm = 90, SpO2Percent = 97.0, MaskEquipped = false, Location = "Columbus", MedicalCondition = "NOMINAL" },
                new() { CrewMemberId = "CRW-04", Name = "SS-1 Dr. Maya Lin", Role = "Science Specialist", HeartRateBpm = 85, SpO2Percent = 99.0, MaskEquipped = false, Location = "Kibo", MedicalCondition = "NOMINAL" }
            },
            CommHistory = new List<EmergencyCommMessageDto>
            {
                new() { MessageId = "INIT-01", Sender = "CAPCOM", Text = "AstroBase, Houston Space Weather desk. Solar flare X9.2 confirmed. CME impact window is T+35 minutes. Muster to Storm Shelter immediately.", TimestampUtc = DateTime.UtcNow.AddSeconds(-20) }
            }
        },
        new EmergencyScenarioDto
        {
            ScenarioId = Guid.Parse("c5555555-5555-5555-5555-555555555555"),
            ScenarioCode = "EMERG-05",
            Title = "LAB 05 – Dual Ammonia Cooling Loop Pump & Bus Failure",
            EmergencyType = "EQUIPMENT_MALFUNCTION",
            Severity = "CRITICAL",
            Location = "External Truss S1 - Internal Active Thermal Control System (IATCS)",
            Briefing = "A massive electrical surge has tripped Main Bus B, abruptly shutting down External Thermal Loop B (ETCS Loop B) anhydrous ammonia pump. Simultaneously, Internal Active Thermal Control Loop A is experiencing thermal runaway due to heat exchanger vapor-lock. Avionics temperatures across the station are rising by 0.6 C/min. Without thermal cooling, computers and life support systems will overheat and shut down in 12 minutes. The crew must shed non-critical electrical loads, reconfigure the Interface Heat Exchanger, cross-tie Bus A to Bus B, and activate the auxiliary coolant pump.",
            EstimatedDurationMinutes = 25,
            TimeLimitSeconds = 360,
            Objectives = new List<string>
            {
                "Silence Master Caution and diagnose thermal loop pump telemetry",
                "Execute Emergency Load Shed Protocol (power down payload racks)",
                "Isolate degraded Main Bus B circuit breakers",
                "Engage Bus A-to-B cross-tie relay to restore avionics power",
                "Start Auxiliary Thermal Coolant Pump Loop A",
                "Verify avionics coolant inlet temperature stabilizes below 18.0 C"
            },
            AvailableActions = new List<string>
            {
                "SILENCE_ALARM",
                "EXECUTE_LOAD_SHED",
                "ISOLATE_BUS_B",
                "ENGAGE_BUS_CROSSTIE",
                "START_AUX_COOLING_PUMP",
                "VERIFY_THERMAL_EQUILIBRIUM"
            },
            Environment = new EmergencyEnvironmentDto
            {
                CabinPressureKpa = 101.3,
                OxygenPercent = 20.9,
                Co2PartialPressureMmhg = 2.0,
                TemperatureC = 29.8,
                SmokeObscurationPercent = 0.0,
                RadiationDoseRateMicroSvHr = 22.0,
                CompartmentIntegrity = "SEALED",
                PressureTrend = "STABLE"
            },
            SystemStatus = new EmergencySystemStatusDto
            {
                MasterAlarmActive = true,
                MasterAlarmSilenced = false,
                MainBusPowerNominal = false,
                BackupPowerActive = false,
                CoolingLoopNominal = false,
                WarningMessage = "ETCS LOOP B PUMP OFF. IATCS INLET TEMP EXCEEDS 28.5 C."
            },
            CrewStatus = new List<EmergencyCrewStatusDto>
            {
                new() { CrewMemberId = "CRW-01", Name = "CDR Alex Vance", Role = "Commander", HeartRateBpm = 95, SpO2Percent = 98.0, MaskEquipped = false, Location = "Destiny", MedicalCondition = "NOMINAL" },
                new() { CrewMemberId = "CRW-02", Name = "FE-1 Elena Rostova", Role = "Flight Engineer", HeartRateBpm = 102, SpO2Percent = 98.0, MaskEquipped = false, Location = "Node 1", MedicalCondition = "NOMINAL" }
            },
            CommHistory = new List<EmergencyCommMessageDto>
            {
                new() { MessageId = "INIT-01", Sender = "CAPCOM", Text = "AstroBase, Houston. We have lost ETCS Loop B pump telemetry. Avionics rack temperatures are spiking. Proceed with emergency load shed per Malfunction Procedure 4.2.", TimestampUtc = DateTime.UtcNow.AddSeconds(-15) }
            }
        },
        new EmergencyScenarioDto
        {
            ScenarioId = Guid.Parse("c6666666-6666-6666-6666-666666666666"),
            ScenarioCode = "EMERG-06",
            Title = "LAB 06 – Severe Decompression Sickness (DCS) / Bends Post-EVA",
            EmergencyType = "MEDICAL_EMERGENCY",
            Severity = "CRITICAL",
            Location = "Quest Airlock Equipment Lock / Crew Health Care Facility (CHeCS)",
            Briefing = "Following a 7.5-hour contingency spacewalk, EVA-2 astronaut Elena Rostova reports acute severe joint pain in her right shoulder and elbow, accompanied by localized mottling (cutis marmorata) and light-headedness. Diagnosis is Type II Neurological/Musculoskeletal Decompression Sickness (the bends) triggered by nitrogen bubble evolution. The crew must immediately place the astronaut in supine restraint, administer 100% high-flow normobaric oxygen via aviator's breathing mask, establish IV hydration, consult the Ground Flight Surgeon, and prepare the Quest airlock or suit for hyperbaric overpressurization.",
            EstimatedDurationMinutes = 25,
            TimeLimitSeconds = 360,
            Objectives = new List<string>
            {
                "Assist affected crew member into zero-g medical restraint harness",
                "Apply Emergency 100% Oxygen Mask at 15 L/min continuous flow",
                "Measure vital signs: Blood Pressure, Heart Rate, and SpO2 telemetry",
                "Initiate tele-health telemedicine conference with Flight Surgeon",
                "Administer oral / IV rehydration fluids per medical directive",
                "Prepare Quest Airlock / EMU for Hyperbaric Overpressurization Protocol"
            },
            AvailableActions = new List<string>
            {
                "SECURE_MEDICAL_RESTRAINT",
                "ADMINISTER_HIGH_O2",
                "MEASURE_VITALS",
                "TELEMEDICINE_FLIGHT_SURGEON",
                "ADMINISTER_IV_FLUIDS",
                "INITIATE_HYPERBARIC_PROTOCOL"
            },
            Environment = new EmergencyEnvironmentDto
            {
                CabinPressureKpa = 101.3,
                OxygenPercent = 20.9,
                Co2PartialPressureMmhg = 2.0,
                TemperatureC = 21.5,
                SmokeObscurationPercent = 0.0,
                RadiationDoseRateMicroSvHr = 22.0,
                CompartmentIntegrity = "SEALED",
                PressureTrend = "STABLE"
            },
            SystemStatus = new EmergencySystemStatusDto
            {
                MasterAlarmActive = false,
                MasterAlarmSilenced = true,
                WarningMessage = "CREW MEDICAL ALERT: TYPE II DECOMPRESSION SICKNESS SYMPTOMS."
            },
            CrewStatus = new List<EmergencyCrewStatusDto>
            {
                new() { CrewMemberId = "CRW-02", Name = "FE-1 Elena Rostova", Role = "Flight Engineer", HeartRateBpm = 118, SpO2Percent = 92.0, MaskEquipped = false, Location = "Quest Airlock", MedicalCondition = "DCS_SYMPTOMS" },
                new() { CrewMemberId = "CRW-01", Name = "CDR Alex Vance", Role = "Commander", HeartRateBpm = 92, SpO2Percent = 98.0, MaskEquipped = false, Location = "Quest Airlock", MedicalCondition = "NOMINAL" },
                new() { CrewMemberId = "CRW-04", Name = "SS-1 Dr. Maya Lin", Role = "Science Specialist / Medical Officer", HeartRateBpm = 86, SpO2Percent = 99.0, MaskEquipped = false, Location = "Quest Airlock", MedicalCondition = "NOMINAL" }
            },
            CommHistory = new List<EmergencyCommMessageDto>
            {
                new() { MessageId = "INIT-01", Sender = "FLIGHT_SURGEON", Text = "AstroBase, Flight Surgeon on private medical loop. Elena's symptoms are consistent with Type II DCS. Put her on 100% O2 mask right away and verify pulse oximetry.", TimestampUtc = DateTime.UtcNow.AddSeconds(-20) }
            }
        },
        new EmergencyScenarioDto
        {
            ScenarioId = Guid.Parse("c7777777-7777-7777-7777-777777777777"),
            ScenarioCode = "EMERG-07",
            Title = "LAB 07 – Station Catastrophic Evacuation & Egress to Soyuz/Dragon",
            EmergencyType = "EMERGENCY_EVACUATION",
            Severity = "CATASTROPHIC",
            Location = "Station Transit Corridor to Docked Emergency Return Vehicles (Node 2 / Node 3)",
            Briefing = "Multiple uncontained orbital debris strikes have ruptured the propulsion module and damaged the station structure beyond recovery. Flight Director has ordered an IMMEDIATE STATION EVACUATION (MAYDAY). All 4 crew members must don Sokol / Crew Dragon pressure suits, gather critical log memory drives and medical kits, seal all module transit hatches behind them to preserve habitat integrity, ingress the return spacecraft, complete emergency hatch leak checks, power up vehicle life support, and execute the emergency undocking separation checklist.",
            EstimatedDurationMinutes = 30,
            TimeLimitSeconds = 420,
            Objectives = new List<string>
            {
                "Declare station-wide MAYDAY abort order over internal intercom",
                "Muster all crew members at emergency return vehicle docking adapters",
                "Retrieve critical hard drives, physical logs, and emergency medical kits",
                "Progressively close and latch all module interconnect hatches",
                "Ingress Emergency Return Spacecraft and close spacecraft hatch",
                "Execute cabin leak check and activate return vehicle avionics",
                "Verify undocking separation latch release"
            },
            AvailableActions = new List<string>
            {
                "DECLARE_MAYDAY",
                "MUSTER_CREW_DOCKING",
                "STOW_CRITICAL_PAYLOADS",
                "SEAL_ALL_HATCHES",
                "INGRESS_RETURN_VEHICLE",
                "RUN_LEAK_CHECK",
                "EXECUTE_UNDOCK"
            },
            Environment = new EmergencyEnvironmentDto
            {
                CabinPressureKpa = 78.4,
                OxygenPercent = 18.2,
                Co2PartialPressureMmhg = 3.8,
                TemperatureC = 16.2,
                SmokeObscurationPercent = 12.0,
                RadiationDoseRateMicroSvHr = 22.0,
                CompartmentIntegrity = "BREACHED",
                PressureTrend = "FALLING_FAST"
            },
            SystemStatus = new EmergencySystemStatusDto
            {
                MasterAlarmActive = true,
                MasterAlarmSilenced = false,
                EvacuationVehicleReady = false,
                WarningMessage = "STATION ABORT ORDER: UNCONTAINED STRUCTURAL INTEGRITY LOSS."
            },
            CrewStatus = new List<EmergencyCrewStatusDto>
            {
                new() { CrewMemberId = "CRW-01", Name = "CDR Alex Vance", Role = "Commander", HeartRateBpm = 125, SpO2Percent = 95.0, MaskEquipped = true, Location = "Node 2", MedicalCondition = "ELEVATED_HEART_RATE" },
                new() { CrewMemberId = "CRW-02", Name = "FE-1 Elena Rostova", Role = "Flight Engineer", HeartRateBpm = 120, SpO2Percent = 96.0, MaskEquipped = true, Location = "Node 2", MedicalCondition = "ELEVATED_HEART_RATE" },
                new() { CrewMemberId = "CRW-03", Name = "FE-2 Marcus Thorne", Role = "Flight Engineer", HeartRateBpm = 122, SpO2Percent = 96.0, MaskEquipped = true, Location = "Node 2", MedicalCondition = "ELEVATED_HEART_RATE" },
                new() { CrewMemberId = "CRW-04", Name = "SS-1 Dr. Maya Lin", Role = "Science Specialist", HeartRateBpm = 115, SpO2Percent = 97.0, MaskEquipped = true, Location = "Node 2", MedicalCondition = "ELEVATED_HEART_RATE" }
            },
            CommHistory = new List<EmergencyCommMessageDto>
            {
                new() { MessageId = "INIT-01", Sender = "FLIGHT_DIRECTOR", Text = "All stations, this is Flight. Station integrity is compromised. All crew execute emergency departure. Board your return vehicles now.", TimestampUtc = DateTime.UtcNow.AddSeconds(-20) }
            }
        }
    };

    public Task<List<EmergencyScenarioDto>> GetScenariosAsync(CancellationToken ct = default)
    {
        return Task.FromResult(PredefinedScenarios);
    }

    public Task<EmergencyScenarioDto?> GetScenarioByIdAsync(Guid scenarioId, CancellationToken ct = default)
    {
        var scenario = PredefinedScenarios.FirstOrDefault(s => s.ScenarioId == scenarioId);
        return Task.FromResult(scenario);
    }

    public Task<EmergencyScenarioDto> StartScenarioAsync(Guid scenarioId, Guid learnerId, CancellationToken ct = default)
    {
        var scenario = PredefinedScenarios.FirstOrDefault(s => s.ScenarioId == scenarioId)
            ?? PredefinedScenarios.First();

        var sessionKey = $"{scenarioId}:{learnerId}";
        var newSession = new EmergencySessionState
        {
            StartTimeUtc = DateTime.UtcNow,
            Environment = new EmergencyEnvironmentDto
            {
                CabinPressureKpa = scenario.Environment.CabinPressureKpa,
                OxygenPercent = scenario.Environment.OxygenPercent,
                Co2PartialPressureMmhg = scenario.Environment.Co2PartialPressureMmhg,
                TemperatureC = scenario.Environment.TemperatureC,
                SmokeObscurationPercent = scenario.Environment.SmokeObscurationPercent,
                RadiationDoseRateMicroSvHr = scenario.Environment.RadiationDoseRateMicroSvHr,
                CompartmentIntegrity = scenario.Environment.CompartmentIntegrity,
                PressureTrend = scenario.Environment.PressureTrend
            },
            SystemStatus = new EmergencySystemStatusDto
            {
                MasterAlarmActive = scenario.SystemStatus.MasterAlarmActive,
                MasterAlarmSilenced = scenario.SystemStatus.MasterAlarmSilenced,
                VentilationActive = scenario.SystemStatus.VentilationActive,
                FireExtinguisherDischarged = scenario.SystemStatus.FireExtinguisherDischarged,
                IsolationHatchClosed = scenario.SystemStatus.IsolationHatchClosed,
                MainBusPowerNominal = scenario.SystemStatus.MainBusPowerNominal,
                BackupPowerActive = scenario.SystemStatus.BackupPowerActive,
                CoolingLoopNominal = scenario.SystemStatus.CoolingLoopNominal,
                StormShelterConfigured = scenario.SystemStatus.StormShelterConfigured,
                ToxicScrubberActive = scenario.SystemStatus.ToxicScrubberActive,
                EvacuationVehicleReady = scenario.SystemStatus.EvacuationVehicleReady,
                WarningMessage = scenario.SystemStatus.WarningMessage
            },
            CrewStatus = scenario.CrewStatus.Select(c => new EmergencyCrewStatusDto
            {
                CrewMemberId = c.CrewMemberId,
                Name = c.Name,
                Role = c.Role,
                HeartRateBpm = c.HeartRateBpm,
                SpO2Percent = c.SpO2Percent,
                MaskEquipped = c.MaskEquipped,
                Location = c.Location,
                MedicalCondition = c.MedicalCondition
            }).ToList(),
            CommHistory = scenario.CommHistory.Select(m => new EmergencyCommMessageDto
            {
                MessageId = Guid.NewGuid().ToString(),
                Sender = m.Sender,
                Channel = m.Channel,
                Text = m.Text,
                TimestampUtc = m.TimestampUtc
            }).ToList(),
            ActiveAlarms = new List<string> { scenario.SystemStatus.WarningMessage }
        };

        _sessions[sessionKey] = newSession;

        // Return a fresh clone of the scenario DTO with the session data
        var sessionDto = new EmergencyScenarioDto
        {
            ScenarioId = scenario.ScenarioId,
            ScenarioCode = scenario.ScenarioCode,
            Title = scenario.Title,
            EmergencyType = scenario.EmergencyType,
            Severity = scenario.Severity,
            Location = scenario.Location,
            Briefing = scenario.Briefing,
            EstimatedDurationMinutes = scenario.EstimatedDurationMinutes,
            TimeLimitSeconds = scenario.TimeLimitSeconds,
            Objectives = scenario.Objectives,
            AvailableActions = scenario.AvailableActions,
            Environment = newSession.Environment,
            SystemStatus = newSession.SystemStatus,
            CrewStatus = newSession.CrewStatus,
            CommHistory = newSession.CommHistory
        };

        return Task.FromResult(sessionDto);
    }

    public Task<EmergencyActionResponseDto> ProcessActionAsync(Guid scenarioId, Guid learnerId, EmergencyActionRequestDto request, CancellationToken ct = default)
    {
        var sessionKey = $"{scenarioId}:{learnerId}";
        if (!_sessions.TryGetValue(sessionKey, out var session))
        {
            // Initialize default session if not found
            StartScenarioAsync(scenarioId, learnerId, ct).Wait(ct);
            session = _sessions[sessionKey];
        }

        var response = new EmergencyActionResponseDto
        {
            Success = true,
            HazardRate = "STABLE"
        };

        var action = request.ActionCode.ToUpperInvariant();

        switch (action)
        {
            case "SILENCE_ALARM":
                session.SystemStatus.MasterAlarmSilenced = true;
                session.SystemStatus.MasterAlarmActive = false;
                session.CompletedObjectives.Add("Silence Master Alarm to establish clear voice communications");
                session.CompletedObjectives.Add("Silence oxygen enrichment warning tone");
                session.CompletedObjectives.Add("Silence fire klaxon and verify crew emergency mask donning");
                session.CompletedObjectives.Add("Silence Master Caution and diagnose thermal loop pump telemetry");
                response.FeedbackMessage = "Master alarm silenced. Acoustic interference cleared; radio loop established.";
                break;

            case "DON_MASK":
                foreach (var crew in session.CrewStatus)
                {
                    crew.MaskEquipped = true;
                    crew.SpO2Percent = Math.Min(99.0, crew.SpO2Percent + 4.0);
                    if (crew.MedicalCondition == "SMOKE_INHALATION" || crew.MedicalCondition == "HYPOXIC")
                    {
                        crew.MedicalCondition = "STABILIZING";
                    }
                }
                session.CompletedObjectives.Add("Don Emergency Quick-Don Masks for all active crew");
                response.FeedbackMessage = "All crew members successfully donned Emergency Quick-Don Masks (100% O2 positive pressure).";
                break;

            case "LOCALIZE_LEAK":
                session.CompletedObjectives.Add("Execute Module Depress localization check");
                response.FeedbackMessage = "Differential ultrasound inspection confirms leak aperture in Node 2 forward shell weld seam.";
                break;

            case "SEAL_HATCH":
                session.SystemStatus.IsolationHatchClosed = true;
                session.Environment.CompartmentIntegrity = "ISOLATED";
                session.Environment.PressureTrend = "STABILIZING";
                session.Environment.CabinPressureKpa = Math.Max(78.5, session.Environment.CabinPressureKpa + 2.0);
                session.CompletedObjectives.Add("Isolate Node 2 Forward & Aft Bulkhead Hatches");
                response.FeedbackMessage = "Forward hatch dogs locked. Node 2 isolated from main habitat. Depressurization halted in survival core.";
                response.HazardRate = "STABILIZING";
                break;

            case "EQUALIZE_VALVES":
            case "CONFIRM_PRESSURE_STABLE":
                session.Environment.PressureTrend = "STABLE";
                session.Environment.CabinPressureKpa = 96.5;
                session.CompletedObjectives.Add("Verify Cabin Pressure stabilization above 75.0 kPa");
                session.IsResolved = true;
                response.FeedbackMessage = "Cabin pressure confirmed stable at 96.5 kPa. Hull containment integrity restored.";
                response.HazardRate = "STABLE";
                break;

            case "SHUTDOWN_OGA":
                session.CompletedObjectives.Add("Disable OGA Electrolyzer Cell stack");
                response.FeedbackMessage = "OGA cell stack powered down. Hydrogen/oxygen generation electrolyzer safely isolated.";
                break;

            case "ISOLATE_O2_VALVE":
                session.CompletedObjectives.Add("Actuate Primary O2 High-Pressure Manifold Isolation Valve");
                response.FeedbackMessage = "Valve OGA-IV-01 closed. High-pressure O2 feed lines isolated from distribution manifold.";
                break;

            case "VENT_LINE_VACUUM":
                session.CompletedObjectives.Add("Vent residual manifold gas to space vacuum");
                response.FeedbackMessage = "External overboard dump valve opened. Residual high-pressure oxygen vented safely to space.";
                break;

            case "INJECT_NITROGEN_DILUTION":
            case "VERIFY_O2_SAFE":
                session.Environment.OxygenPercent = 21.2;
                session.Environment.CabinPressureKpa = 101.3;
                session.CompletedObjectives.Add("Initiate Nitrogen dilution flow into Destiny Lab");
                session.CompletedObjectives.Add("Verify Cabin O2 partial pressure drops below 23.5 kPa");
                session.IsResolved = true;
                response.FeedbackMessage = "N2 dilution cycle complete. Cabin oxygen fraction reduced to 21.2%. Flammability hazard eliminated.";
                response.HazardRate = "STABLE";
                break;

            case "CUT_RACK_POWER":
                session.CompletedObjectives.Add("Cut power to Avionics Rack AR-3 to eliminate ignition source");
                response.FeedbackMessage = "Avionics Rack AR-3 circuit breakers pulled. Electrical ignition source eliminated.";
                break;

            case "SHUTDOWN_VENTILATION":
                session.SystemStatus.VentilationActive = false;
                session.CompletedObjectives.Add("Emergency shutdown of Inter-Module Ventilation (IMV) fans");
                response.FeedbackMessage = "IMV fans stopped. Forced airflow ceased to deprive microgravity flame zone of oxygen.";
                break;

            case "DISCHARGE_EXTINGUISHER":
                session.SystemStatus.FireExtinguisherDischarged = true;
                session.Environment.SmokeObscurationPercent = 15.0;
                session.Environment.TemperatureC = 23.0;
                session.CompletedObjectives.Add("Deploy and discharge PFE (Portable Fire Extinguisher) into rack port");
                response.FeedbackMessage = "Fine water mist extinguisher discharged through fire injection port. Open combustion suppressed.";
                break;

            case "VERIFY_THERMAL_EXTINCTION":
            case "ENGAGE_TOXIC_SCRUBBER":
                session.SystemStatus.ToxicScrubberActive = true;
                session.Environment.SmokeObscurationPercent = 0.5;
                session.Environment.Co2PartialPressureMmhg = 2.1;
                session.CompletedObjectives.Add("Verify thermal extinction via infrared camera telemetry");
                session.CompletedObjectives.Add("Engage Emergency Toxic Atmosphere Scrubber (ETAS) for CO/HCN scrub");
                session.IsResolved = true;
                response.FeedbackMessage = "Thermal imaging confirms cold rack. ETAS toxic atmosphere scrubber active; CO/smoke particulates clearing.";
                response.HazardRate = "STABLE";
                break;

            case "ACKNOWLEDGE_ALERT":
                session.CompletedObjectives.Add("Acknowledge Space Weather Advisory and notify all station crew");
                response.FeedbackMessage = "Space Weather Advisory acknowledged. Station-wide radiation advisory broadcast.";
                break;

            case "DEPLOY_WATER_WALLS":
                session.SystemStatus.StormShelterConfigured = true;
                session.Environment.RadiationDoseRateMicroSvHr = 280.0;
                session.CompletedObjectives.Add("Deploy hydrogen-rich water wall shielding around Service Module sleep stations");
                response.FeedbackMessage = "High-density water wall bladders deployed. 12 g/cm2 shielding mass added around shelter core.";
                break;

            case "POSITION_POLYETHYLENE_CARGO":
            case "MUSTER_CREW_STORM_SHELTER":
            case "CALIBRATE_DOSIMETERS":
            case "CONSULT_FLIGHT_SURGEON":
                session.Environment.RadiationDoseRateMicroSvHr = 42.0;
                session.CompletedObjectives.Add("Position polyethylene cargo containers along outer orbital hull vector");
                session.CompletedObjectives.Add("Muster all 4 crew members inside designated Storm Shelter core");
                session.CompletedObjectives.Add("Verify crew personal dosimeter telemetry remains < 50 mSv cumulative");
                session.CompletedObjectives.Add("Conduct teleconference with Mission Control Radiation Health Officer");
                session.IsResolved = true;
                response.FeedbackMessage = "All 4 crew mustered in shielded Service Module shelter. Accumulated dose safely buffered within limits.";
                response.HazardRate = "STABLE";
                break;

            case "EXECUTE_LOAD_SHED":
                session.CompletedObjectives.Add("Execute Emergency Load Shed Protocol (power down payload racks)");
                response.FeedbackMessage = "Non-essential payload racks powered down. Thermal heat generation decreased by 8.4 kW.";
                break;

            case "ISOLATE_BUS_B":
                session.CompletedObjectives.Add("Isolate degraded Main Bus B circuit breakers");
                response.FeedbackMessage = "Main Bus B isolated to prevent thermal cascading and short-circuit faults.";
                break;

            case "ENGAGE_BUS_CROSSTIE":
                session.SystemStatus.BackupPowerActive = true;
                session.CompletedObjectives.Add("Engage Bus A-to-B cross-tie relay to restore avionics power");
                response.FeedbackMessage = "Cross-tie relay closed. Essential Bus B avionics powered via Bus A solar array channels.";
                break;

            case "START_AUX_COOLING_PUMP":
            case "VERIFY_THERMAL_EQUILIBRIUM":
                session.SystemStatus.CoolingLoopNominal = true;
                session.Environment.TemperatureC = 21.5;
                session.CompletedObjectives.Add("Start Auxiliary Thermal Coolant Pump Loop A");
                session.CompletedObjectives.Add("Verify avionics coolant inlet temperature stabilizes below 18.0 C");
                session.IsResolved = true;
                response.FeedbackMessage = "Auxiliary cooling pump operating nominally at 2,400 RPM. Avionics loop temperature stabilized at 17.2 C.";
                response.HazardRate = "STABLE";
                break;

            case "SECURE_MEDICAL_RESTRAINT":
                session.CompletedObjectives.Add("Assist affected crew member into zero-g medical restraint harness");
                response.FeedbackMessage = "Patient secured in supine medical restraint harness in CHeCS sickbay.";
                break;

            case "ADMINISTER_HIGH_O2":
                var elena = session.CrewStatus.FirstOrDefault(c => c.CrewMemberId == "CRW-02");
                if (elena != null)
                {
                    elena.MaskEquipped = true;
                    elena.SpO2Percent = 99.0;
                    elena.HeartRateBpm = 95;
                }
                session.CompletedObjectives.Add("Apply Emergency 100% Oxygen Mask at 15 L/min continuous flow");
                response.FeedbackMessage = "High-flow 100% oxygen delivery active via aviator mask. Nitrogen washout in bloodstream underway.";
                break;

            case "MEASURE_VITALS":
            case "TELEMEDICINE_FLIGHT_SURGEON":
            case "ADMINISTER_IV_FLUIDS":
            case "INITIATE_HYPERBARIC_PROTOCOL":
                var patient = session.CrewStatus.FirstOrDefault(c => c.CrewMemberId == "CRW-02");
                if (patient != null)
                {
                    patient.MedicalCondition = "RECOVERING";
                    patient.HeartRateBpm = 78;
                }
                session.CompletedObjectives.Add("Measure vital signs: Blood Pressure, Heart Rate, and SpO2 telemetry");
                session.CompletedObjectives.Add("Initiate tele-health telemedicine conference with Flight Surgeon");
                session.CompletedObjectives.Add("Administer oral / IV rehydration fluids per medical directive");
                session.CompletedObjectives.Add("Prepare Quest Airlock / EMU for Hyperbaric Overpressurization Protocol");
                session.IsResolved = true;
                response.FeedbackMessage = "Hyperbaric recompression protocol initiated with Flight Surgeon oversight. Joint pain resolving; vitals stable.";
                response.HazardRate = "STABLE";
                break;

            case "DECLARE_MAYDAY":
                session.CompletedObjectives.Add("Declare station-wide MAYDAY abort order over internal intercom");
                response.FeedbackMessage = "Station-wide MAYDAY broadcast. Emergency return transponder activated.";
                break;

            case "MUSTER_CREW_DOCKING":
                foreach (var crew in session.CrewStatus)
                {
                    crew.Location = "Return Vehicle Vestibule";
                }
                session.CompletedObjectives.Add("Muster all crew members at emergency return vehicle docking adapters");
                response.FeedbackMessage = "All 4 crew members accounted for at docking vestibule. Pressure suits verified.";
                break;

            case "STOW_CRITICAL_PAYLOADS":
                session.CompletedObjectives.Add("Retrieve critical hard drives, physical logs, and emergency medical kits");
                response.FeedbackMessage = "Critical mission memory cubes and survival medical packs secured in return vehicle stowage.";
                break;

            case "SEAL_ALL_HATCHES":
                session.SystemStatus.IsolationHatchClosed = true;
                session.CompletedObjectives.Add("Progressively close and latch all module interconnect hatches");
                response.FeedbackMessage = "Station interconnect hatches sealed in sequence. Habitat isolated from return vehicle.";
                break;

            case "INGRESS_RETURN_VEHICLE":
                session.SystemStatus.EvacuationVehicleReady = true;
                foreach (var crew in session.CrewStatus)
                {
                    crew.Location = "Return Spacecraft Cabin";
                    crew.MedicalCondition = "STATION_EVACUATION_READY";
                }
                session.CompletedObjectives.Add("Ingress Emergency Return Spacecraft and close spacecraft hatch");
                response.FeedbackMessage = "Crew strapped into return couches. Spacecraft pressure hatch closed and sealed.";
                break;

            case "RUN_LEAK_CHECK":
            case "EXECUTE_UNDOCK":
                session.CompletedObjectives.Add("Execute cabin leak check and activate return vehicle avionics");
                session.CompletedObjectives.Add("Verify undocking separation latch release");
                session.IsResolved = true;
                response.FeedbackMessage = "Docking hooks released. Departure thrusters fired. Spacecraft safely separated from compromised station.";
                response.HazardRate = "STABLE";
                break;

            case "REPORT_STATUS":
                session.CompletedObjectives.Add("Report cabin integrity status to Houston CapCom");
                response.FeedbackMessage = "Status transmitted to Capcom. Telemetry confirms module isolated and pressure nominal.";
                break;

            default:
                response.FeedbackMessage = $"Action '{request.ActionCode}' executed and logged by flight controller.";
                break;
        }

        response.Environment = session.Environment;
        response.SystemStatus = session.SystemStatus;
        response.CrewStatus = session.CrewStatus;
        response.ActiveAlarms = session.SystemStatus.MasterAlarmActive ? new List<string> { session.SystemStatus.WarningMessage } : new List<string>();
        response.CompletedObjectives = session.CompletedObjectives.ToList();
        response.IsResolved = session.IsResolved;
        response.IsFailed = session.IsFailed;
        response.FailureReason = session.FailureReason;

        return Task.FromResult(response);
    }

    public Task<EmergencyCommMessageDto> SendCommunicationAsync(Guid scenarioId, Guid learnerId, EmergencyCommRequestDto request, CancellationToken ct = default)
    {
        var sessionKey = $"{scenarioId}:{learnerId}";
        if (!_sessions.TryGetValue(sessionKey, out var session))
        {
            StartScenarioAsync(scenarioId, learnerId, ct).Wait(ct);
            session = _sessions[sessionKey];
        }

        // Add user message
        var crewMsg = new EmergencyCommMessageDto
        {
            MessageId = Guid.NewGuid().ToString(),
            Sender = "CREW",
            Channel = "SPACE_TO_GROUND_1",
            Text = request.MessageText,
            TimestampUtc = DateTime.UtcNow
        };
        session.CommHistory.Add(crewMsg);

        // Generate context-aware automated response from CAPCOM or Flight Surgeon
        string replyText;
        string sender = "CAPCOM";

        var text = request.MessageText.ToLowerInvariant();
        if (text.Contains("mask") || text.Contains("don"))
        {
            replyText = "Copy that, AstroBase. Good initiative. Verify 100% O2 flow and ensure all crew visors are locked.";
        }
        else if (text.Contains("hatch") || text.Contains("isolate") || text.Contains("seal"))
        {
            replyText = "Houston copies hatch isolation. We see delta-P stabilizing on console telemetry. Stand by for module leak check.";
        }
        else if (text.Contains("fire") || text.Contains("extinguish") || text.Contains("smoke"))
        {
            replyText = "AstroBase, Houston. Verify IMV shutoff before discharging extinguisher to avoid spreading combustion particulates.";
        }
        else if (text.Contains("medical") || text.Contains("doctor") || text.Contains("dcs") || text.Contains("pain"))
        {
            sender = "FLIGHT_SURGEON";
            replyText = "Flight Surgeon here. Keep the patient horizontal and maintain 100% O2 mask. Prepare hyperbaric bag or suit repress.";
        }
        else if (text.Contains("evacuate") || text.Contains("mayday") || text.Contains("undock"))
        {
            replyText = "Houston copies MAYDAY. Emergency undocking authorized on Flight Director command. Proceed with hatch closure.";
        }
        else
        {
            replyText = $"Houston copies your transmission: \"{request.MessageText}\". Telemetry is being monitored continuously by Flight.";
        }

        var capcomMsg = new EmergencyCommMessageDto
        {
            MessageId = Guid.NewGuid().ToString(),
            Sender = sender,
            Channel = "SPACE_TO_GROUND_1",
            Text = replyText,
            TimestampUtc = DateTime.UtcNow.AddSeconds(2)
        };
        session.CommHistory.Add(capcomMsg);

        return Task.FromResult(capcomMsg);
    }

    public async Task<EmergencyCompleteResponseDto> CompleteScenarioAsync(Guid scenarioId, Guid learnerId, EmergencyCompleteRequestDto request, CancellationToken ct = default)
    {
        var sessionKey = $"{scenarioId}:{learnerId}";
        _sessions.TryGetValue(sessionKey, out var session);

        var scenario = PredefinedScenarios.FirstOrDefault(s => s.ScenarioId == scenarioId)
            ?? PredefinedScenarios.First();

        var elapsedSeconds = session != null ? (DateTime.UtcNow - session.StartTimeUtc).TotalSeconds : 145.0;
        var completedCount = session?.CompletedObjectives.Count ?? request.ExecutedChecklistItems.Count;
        var totalObjectives = Math.Max(1, scenario.Objectives.Count);

        var protocolAdherence = (int)Math.Min(100, Math.Round((double)completedCount / totalObjectives * 100.0));
        var crewSurvival = session != null && session.IsFailed ? 0 : 100;

        // Base score computation
        var score = (int)Math.Round((protocolAdherence * 0.7) + (crewSurvival * 0.3));
        if (elapsedSeconds < scenario.TimeLimitSeconds && score >= 70)
        {
            score = Math.Min(100, score + 5); // bonus for timely resolution
        }

        var isPassed = score >= 75;
        var certificationLevel = isPassed ? "CERTIFIED_EMERGENCY_SPECIALIST" : "REMEDIAL_TRAINING_REQUIRED";

        var response = new EmergencyCompleteResponseDto
        {
            Score = score,
            IsPassed = isPassed,
            EmergencyCertification = certificationLevel,
            ElapsedSeconds = Math.Round(elapsedSeconds, 1),
            ProtocolAdherencePercent = protocolAdherence,
            CrewSurvivalScore = crewSurvival,
            CompletedObjectives = session?.CompletedObjectives.ToList() ?? request.ExecutedChecklistItems,
            SafetyViolations = session?.SafetyViolations ?? new List<string>(),
            Recommendations = new List<string>
            {
                "Always verify master alarm silencing immediately to establish clear intercom command communications.",
                "Prioritize Life Safety (donning oxygen masks) over hardware diagnosis in all atmospheric contingencies.",
                "Maintain continuous closed-loop communications with Flight Control during emergency execution."
            },
            FlightDirectorDebrief = isPassed
                ? $"EXCELLENT RESPONSE: The crew handled the {scenario.Title} scenario with precision. All immediate life-safety actions were executed systematically, hazard escalation was arrested, and vehicle integrity was successfully preserved. Flight Director grants operational clearance for advanced spaceflight emergency operations."
                : $"SIMULATION DEBRIEF: Deficiencies were noted during the {scenario.Title} scenario. Key emergency checklist items were skipped or executed out of sequence. Review the standard flight rule hierarchy (Life Safety -> Vehicle Survival -> Mission Objectives) and repeat the simulation."
        };

        // Try to record attempt in database if matching practical exercise exists
        try
        {
            var exercise = await _context.PracticalExercises
                .FirstOrDefaultAsync(e => e.Title.Contains(scenario.ScenarioCode) || e.Title.Contains(scenario.EmergencyType), ct);

            if (exercise != null)
            {
                var attempt = new PracticalExerciseAttempt
                {
                    PracticalExerciseAttemptId = Guid.NewGuid(),
                    PracticalExerciseId = exercise.PracticalExerciseId,
                    LearnerId = learnerId,
                    ActionHistory = System.Text.Json.JsonSerializer.Serialize(request),
                    Score = score,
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
            // Non-critical persistence failure will not fail the response
        }

        return response;
    }
}
