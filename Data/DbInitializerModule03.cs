using System.Text.Json;
using AstroBase.API.Models;
using Microsoft.EntityFrameworkCore;

namespace AstroBase.API.Data;

public static class DbInitializerModule03
{
    public static readonly Guid Module03Id = Guid.Parse("77777777-7777-7777-7777-777777777777");

    public static async Task SeedModule03Async(ApplicationDbContext context, Guid courseId)
    {
        var existingModule = await context.TrainingModules
            .Include(m => m.Lessons)
                .ThenInclude(l => l.Sections)
            .Include(m => m.Lessons)
                .ThenInclude(l => l.QuizQuestions)
            .Include(m => m.Lessons)
                .ThenInclude(l => l.PracticalExercises)
            .FirstOrDefaultAsync(m => m.ModuleNumber == 3 && m.CourseId == courseId);

        if (existingModule == null)
        {
            var module03 = new TrainingModule
            {
                TrainingModuleId = Module03Id,
                CourseId = courseId,
                ModuleNumber = 3,
                Title = "EVA & ASTRONAUT OPERATIONS",
                Description = "Learn how astronauts prepare for and perform Extravehicular Activities (EVAs), operate spacesuits, use safety equipment, handle tools, and complete external spacecraft or planetary surface operations.",
                Difficulty = "Intermediate / Practical Operations",
                EstimatedDurationMinutes = 360,
                IsPublished = true,
                CreatedAt = DateTime.UtcNow,
                Lessons = CreateModule03Lessons()
            };

            context.TrainingModules.Add(module03);
            await context.SaveChangesAsync();
        }
        else
        {
            // Verify if lessons are present
            if (!existingModule.Lessons.Any())
            {
                var lessons = CreateModule03Lessons();
                foreach (var l in lessons)
                {
                    l.TrainingModuleId = existingModule.TrainingModuleId;
                    context.Lessons.Add(l);
                }
                await context.SaveChangesAsync();
            }
        }
    }

    private static List<Lesson> CreateModule03Lessons()
    {
        return new List<Lesson>
        {
            CreateLesson01(),
            CreateLesson02(),
            CreateLesson03(),
            CreateLesson04(),
            CreateLesson05(),
            CreateLesson06()
        };
    }

    private static Lesson CreateLesson01()
    {
        var lessonId = Guid.Parse("88888888-8888-8888-8888-888888888801");
        var exerciseId = Guid.Parse("99999999-9999-9999-9999-999999999901");

        return new Lesson
        {
            LessonId = lessonId,
            TrainingModuleId = Module03Id,
            LessonNumber = 1,
            Title = "Extravehicular Activity (EVA) Fundamentals",
            Description = "Master the operational doctrines, history, crew hierarchy, and microgravity locomotion principles governing human spacewalks outside pressurized spacecraft hulls.",
            Content = "This foundational lesson examines extravehicular activity categories, hazardous environmental boundaries in low Earth orbit, and command communication protocols.",
            EstimatedDurationMinutes = 55,
            SortOrder = 1,
            IsPublished = true,
            Sections = new List<LessonSection>
            {
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "1. Introduction & Learning Objectives",
                    SectionType = "introduction",
                    SortOrder = 1,
                    Content = @"### Overview
An **Extravehicular Activity (EVA)** is any operation conducted by an astronaut outside the protective, pressurized environment of a spacecraft. In aerospace engineering, an EVA is not merely a spacewalk—it is a critical operational maneuver requiring full physical isolation, self-contained life support, and extreme safety redundancy.

#### Core Learning Objectives:
- Distinguish between Microgravity EVAs (orbital construction and repair) and Surface EVAs (planetary geology and habitat deployment).
- Analyze the historical evolution of EVA systems from Alexei Leonov (Voskhod 2, 1965) and Ed White (Gemini IV) to modern ISS 8-hour construction sorties.
- Quantify the extreme environmental hazards: vacuum conditions ($10^{-10}\text{ Torr}$), thermal cycling ($-156^\circ\text{C}$ to $+121^\circ\text{C}$), space radiation, and micrometeoroids.
- Master the division of responsibilities: **EVA-1 (Lead Spacewalker, Red Stripes)**, **EVA-2 (Support Spacewalker, Plain White)**, **IV (Intravehicular Crew Controller)**, and **Ground CapCom (Capsule Communicator)**."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "2. EVA Classifications: Orbital vs Surface Operations",
                    SectionType = "theory",
                    SortOrder = 2,
                    Content = @"### Typology of Spacewalks
1. **Microgravity (Orbital) EVA:**
   - Conducted in perpetual free-fall where astronauts experience apparent weightlessness.
   - Requires continuous mechanical tethering or rigid foot restraint attachment to external handrails and Canadarm2.
   - Inadvertent separation leads to orbital drift and potential loss of crew if secondary propulsion (SAFER) is not immediately activated.

2. **Planetary Surface EVA (Lunar & Martian):**
   - Conducted in partial gravity ($0.166\text{ g}$ on the Moon, $0.38\text{ g}$ on Mars).
   - Locomotion transitions from handrail translation to walking, loping, or hopping over rugged regolith terrain.
   - Primary hazards include abrasive regolith dust intrusion into rotary joint seals and unshielded surface solar radiation."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "3. Environmental Hazards & Human Microgravity Dynamics",
                    SectionType = "deep_dive",
                    SortOrder = 3,
                    Content = @"### Space Vacuum & Thermal Flux
Outside the spacecraft hull, astronauts encounter physics unlike any terrestrial environment:
- **Zero Pressure ($P \approx 0\text{ kPa}$):** Total absence of ambient pressure means exposed human bodily fluids would boil at body temperature ($37^\circ\text{C}$) via ebullism within 15 seconds.
- **Radiation Flux:** Without Earth's atmospheric filtration, EVAs encounter unfiltered Galactic Cosmic Rays (GCR), Solar Particle Events (SPE), and high-intensity ultraviolet (UV) radiation.
- **Micrometeoroids and Orbital Debris (MMOD):** Millimeter-sized hypervelocity particulates traveling at $7\text{ to }10\text{ km/s}$ possess kinetic energy capable of puncturing multiple composite fabric layers."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "4. EVA Communications, Coordination & Roles",
                    SectionType = "engineering_cases",
                    SortOrder = 4,
                    Content = @"### Crew Hierarchy & Communication Discipline
During a flight EVA, strict voice protocols are enforced on Space-to-Ground audio loops:
- **EV-1 (Red Striped Suit):** Directs the worksite sequence, manipulates critical orbital connectors, and verifies tether positioning.
- **EV-2 (Solid White Suit):** Provides secondary tether monitoring, operates tool caddies, and confirms torque readouts.
- **IV Crew Member:** Stationed at the robotic workstation inside the Cupola/Destiny module, guiding the spacewalkers step-by-step through the flight checklist.
- **Three-Way Communication Loop:** Every callout (e.g., 'EV-1: Jumper B4 seated and locked') is repeated back verbatim by the IV and logged by Houston MCC flight directors."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "5. Key Terminology & Reference Citations",
                    SectionType = "key_takeaway",
                    SortOrder = 5,
                    Content = @"### Essential Terminology:
- **EVA:** Extravehicular Activity.
- **EMU:** Extravehicular Mobility Unit.
- **MMOD:** Micrometeoroid and Orbital Debris.
- **CapCom:** Capsule Communicator (Flight Controller in Mission Control).
- **AOS / LOS:** Acquisition of Signal / Loss of Signal.

### Official NASA Technical Citations:
- NASA Johnson Space Center: *Extravehicular Activities (EVA) Standard Operating Procedures* (NASA JSC-66442).
- NASA History Division: *Walking to Olympus: An EVA Chronology* (Monographs in Aerospace History No. 50)."
                }
            },
            QuizQuestions = new List<AssessmentQuestion>
            {
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    QuestionText = "How is the Lead Spacewalker (EV-1) visually distinguished from the secondary spacewalker (EV-2) on the ISS?",
                    Options = JsonSerializer.Serialize(new[] {
                        "EV-1 wears bright orange tactical gloves",
                        "EV-1 has prominent red barber-pole stripes on the arms and legs of the suit",
                        "EV-1 wears a gold-plated chest backpack",
                        "EV-1 has blue shoulder epaulets"
                    }),
                    CorrectAnswer = 1,
                    Explanation = "NASA Extravehicular Mobility Units (EMUs) distinguish the lead spacewalker (EV-1) with red diagonal stripes on the legs and arms, while EV-2 wears a plain white suit.",
                    SortOrder = 1
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    QuestionText = "What phenomenon occurs if unprotected human tissue is exposed to the vacuum of space?",
                    Options = JsonSerializer.Serialize(new[] {
                        "Immediate freezing solid within 1 second",
                        "Ebullism, where moisture and body fluids vaporize at normal body temperature due to near-zero ambient pressure",
                        "Instant combustion due to pure cosmic friction",
                        "Violent structural expansion of the skeleton"
                    }),
                    CorrectAnswer = 1,
                    Explanation = "At pressures below the Armstrong Limit (~6.3 kPa), body fluids (saliva, tears, and moisture in the lungs) boil at normal body temperature (37°C) through ebullism.",
                    SortOrder = 2
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    QuestionText = "What is the primary role of the Intravehicular (IV) crew member during an EVA sortie?",
                    Options = JsonSerializer.Serialize(new[] {
                        "Sleeping to preserve cabin oxygen supplies",
                        "Guiding spacewalkers step-by-step through the procedure checklist and coordinating robotic arm maneuvers",
                        "Remotely piloting the space station main thrusters",
                        "Preparing meals in the galley exclusively"
                    }),
                    CorrectAnswer = 1,
                    Explanation = "The IV crew member inside the pressurized habitat acts as the spacewalkers' copilot, reading checklists, monitoring biometrics and consumables, and operating Canadarm2.",
                    SortOrder = 3
                }
            },
            PracticalExercises = new List<PracticalExercise>
            {
                new()
                {
                    PracticalExerciseId = exerciseId,
                    LessonId = lessonId,
                    ExerciseNumber = 1,
                    Title = "LAB 01 – Spacesuit Inspection & Component Triage",
                    Scenario = "Pre-flight airlock telemetry alert: You are performing the mandatory 24-hour pre-EVA suit audit in the Quest Equipment Lock. The helmet visor assembly (EVVA) shows faint optical scratching, and glove wrist rotary bearings have registered 12% higher rotational friction. Inspect the suit hardware and evaluate flight readiness.",
                    LearningObjective = "Identify EMU spacesuit subsystems, detect hazardous seal or bearing faults, and make formal flight safety recommendations.",
                    InitialConditions = JsonSerializer.Serialize(new {
                        suitId = "EMU-3008",
                        suitPressureKpa = 29.6,
                        wristBearingTorque = "0.85 Nm (High friction)",
                        evvaVisorScratchDepth = "0.08 mm (Within safe margin)",
                        plssSecondaryOxygenPsi = 6200,
                        inspectionMode = "GUIDED_TRAINING"
                    }),
                    AvailableActions = JsonSerializer.Serialize(new[] {
                        new { id = "lubricate_bearing", label = "Apply Braycote Vacuum Lubricant to Wrist Rotary Bearing", impact = "Restores rotational torque to nominal 0.45 Nm" },
                        new { id = "replace_evva_visor", label = "Replace EVVA Outer Thermal Shield Visor", impact = "Eliminates optical scratch risk during high solar reflection" },
                        new { id = "bypass_leak_check", label = "Skip Secondary Glove Integrity Pressure Test", impact = "Violates flight safety protocol (-30 score)" },
                        new { id = "verify_all_seals", label = "Execute Full 60-Second Helium Decay Leak Check", impact = "Validates seal integrity with 0.05 kPa/min decay" }
                    }),
                    EvaluationCriteria = JsonSerializer.Serialize(new {
                        recommendedSequence = new[] { "lubricate_bearing", "replace_evva_visor", "verify_all_seals" },
                        passScore = 80
                    }),
                    SortOrder = 1
                }
            }
        };
    }

    private static Lesson CreateLesson02()
    {
        var lessonId = Guid.Parse("88888888-8888-8888-8888-888888888802");
        var exerciseId = Guid.Parse("99999999-9999-9999-9999-999999999902");

        return new Lesson
        {
            LessonId = lessonId,
            TrainingModuleId = Module03Id,
            LessonNumber = 2,
            Title = "Spacesuit Components and Life Support",
            Description = "Explore the engineering architecture of the Extravehicular Mobility Unit (EMU), Primary Life Support System (PLSS), thermal sublimator, and tactile mobility joints.",
            Content = "This lesson analyzes the spacesuit as an autonomous single-person spacecraft, detailing multi-layer fabric protection, oxygen loops, and CO2 scrubbing canisters.",
            EstimatedDurationMinutes = 60,
            SortOrder = 2,
            IsPublished = true,
            Sections = new List<LessonSection>
            {
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "1. The Spacesuit as an Autonomous Personal Spacecraft",
                    SectionType = "introduction",
                    SortOrder = 1,
                    Content = @"### Overview
A spacesuit is not simply clothing—it is an autonomous, self-propelled, anthropomorphic spacecraft. It must independently generate internal atmospheric pressure, circulate breathable oxygen, scrub carbon dioxide, reject kilowatts of metabolic heat, shield against hypervelocity micrometeoroids, provide wireless communications, and allow intricate manual dexterity."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "2. Multi-Layer Pressure & Thermal Garment (TMG)",
                    SectionType = "theory",
                    SortOrder = 2,
                    Content = @"### Layered Architecture of the EMU
The NASA Extravehicular Mobility Unit (EMU) consists of 14 engineered fabric and structural layers:
1. **Liquid Cooling and Ventilation Garment (LCVG):** Spandex liner laced with 91 meters of ethyl-vinyl tubing circulating chilled water ($15^\circ\text{C}$) directly against the skin to absorb astronaut body heat.
2. **Pressure Bladder:** High-strength urethane-coated nylon holding $29.6\text{ kPa}$ ($4.3\text{ psi}$) pure oxygen atmosphere.
3. **Restraint Layer:** Dacron polyester mesh preventing the pressure bladder from ballooning out of shape.
4. **Thermal Micrometeoroid Garment (TMG):** 7 layers of aluminized Mylar radiation insulation, followed by 5 layers of Kevlar and an outer shell of Ortho-Fabric (Gore-Tex, Kevlar, and Nomex)."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "3. Primary Life Support System (PLSS) & Sublimator",
                    SectionType = "deep_dive",
                    SortOrder = 3,
                    Content = @"### Backpack Life Support Thermodynamics
The PLSS backpack provides up to 8.5 hours of autonomous life support:
- **Oxygen Supply:** Primary composite tanks store gaseous $O_2$ at $5,860\text{ kPa}$ ($850\text{ psi}$), regulated down to $29.6\text{ kPa}$.
- **Carbon Dioxide Removal:** Circulating air flows through regenerable Metal Oxide (MetOx) or Lithium Hydroxide (LiOH) chemical canisters.
- **Water Sublimator:** Cooling water absorbs heat from the LCVG and sublimates directly into space vacuum through a porous nickel plate, venting ice vapor to reject heat without moving parts."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "4. Helmet Assembly, Gloves, and Tactile Mobility",
                    SectionType = "engineering_cases",
                    SortOrder = 4,
                    Content = @"### Sensory & Joint Articulation
- **Extravehicular Visor Assembly (EVVA):** Polycarbonate helmet fitted with a 24-karat gold-coated visor that reflects 90% of solar infrared thermal radiation.
- **Phase VI Tactile Gloves:** Feature RTV silicone palm grips and fingertip resistance heaters. Pressurized gloves require substantial hand strength; spacewalkers train extensively to prevent debilitating forearm fatigue.
- **Rotary Bearing Rings:** Precision ball bearings installed at the shoulders, wrists, waist, and ankles allow 360-degree rotation without fabric binding under pressure."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "5. Key Takeaways & NASA Space Heritage",
                    SectionType = "key_takeaway",
                    SortOrder = 5,
                    Content = @"### Engineering Summary:
- **Internal Pressure:** 29.6 kPa pure O2 provides sufficient partial pressure while maintaining joint flexibility.
- **Secondary Oxygen Pack (SOP):** Twin high-pressure tanks provide 30 minutes of emergency reserve gas if suit puncture occurs.
- **Citations:** NASA Human Spaceflight Technical Report *Extravehicular Mobility Unit (EMU) Systems Briefing* (NASA TM-104784)."
                }
            },
            QuizQuestions = new List<AssessmentQuestion>
            {
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    QuestionText = "How does the spacesuit's Liquid Cooling and Ventilation Garment (LCVG) remove metabolic heat from an astronaut?",
                    Options = JsonSerializer.Serialize(new[] {
                        "By blowing chilled compressed nitrogen gas across the face",
                        "By circulating chilled water through 90+ meters of tubing in direct contact with the astronaut's skin",
                        "By radiating heat directly through an aluminum chest plate",
                        "By venting body perspiration into the vacuum of space through fabric pores"
                    }),
                    CorrectAnswer = 1,
                    Explanation = "The LCVG circulates chilled water through fine plastic tubing woven into elastic fabric against the skin, conducting body heat away to the PLSS sublimator.",
                    SortOrder = 1
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    QuestionText = "What is the function of the 24k gold coating on the outer helmet visor (EVVA)?",
                    Options = JsonSerializer.Serialize(new[] {
                        "To prevent magnetic interference from cosmic rays",
                        "To reflect up to 90% of hazardous solar infrared and ultraviolet radiation",
                        "To conduct electricity to the helmet defogger",
                        "Purely decorative tradition honoring the Apollo program"
                    }),
                    CorrectAnswer = 1,
                    Explanation = "The thin vapor-deposited gold coating acts as a selective optical filter that reflects intense solar heat and blinding rays while allowing visible light through.",
                    SortOrder = 2
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    QuestionText = "Why does the NASA EMU operate at 29.6 kPa (4.3 psi) instead of sea-level atmospheric pressure (101.3 kPa)?",
                    Options = JsonSerializer.Serialize(new[] {
                        "Because the oxygen tanks are too small to fill a higher pressure suit",
                        "Because high pressure turns the suit into a rigid, unbendable balloon, severely restricting astronaut joint mobility",
                        "Because higher pressure causes the helmet visor to crack in vacuum",
                        "To save electrical battery power on the fans"
                    }),
                    CorrectAnswer = 1,
                    Explanation = "At 101.3 kPa, the pressure differential against vacuum turns suit limbs into rock-hard balloons. 29.6 kPa of pure O2 provides adequate oxygenation while permitting joint articulation.",
                    SortOrder = 3
                }
            },
            PracticalExercises = new List<PracticalExercise>
            {
                new()
                {
                    PracticalExerciseId = exerciseId,
                    LessonId = lessonId,
                    ExerciseNumber = 2,
                    Title = "LAB 02 – EVA Readiness Assessment & Go/No-Go Decision",
                    Scenario = "Telemetry verification in Quest Airlock: Astronaut EVA-2's PLSS sublimator feed pressure reads 18.2 psi (nominal: 15.0 ± 1.5 psi), and Primary O2 flow rate is 0.11 lb/hr. Perform the structured system assessment, cross-check secondary oxygen reserves, and render the formal Go / No-Go call to Houston.",
                    LearningObjective = "Audit PLSS life-support telemetry, cross-reference flight rule tolerances, and make authoritative safety Go/No-Go determinations.",
                    InitialConditions = JsonSerializer.Serialize(new {
                        astronaut = "EV-2 (Support Spacewalker)",
                        plssOxygenPressurePsi = 850,
                        sopReservePsi = 6000,
                        sublimatorFeedPsi = 18.2,
                        batteryVoltage = 29.4,
                        suitPressureKpa = 29.6,
                        flightRuleLimit = "Max Sublimator Feed: 19.5 psi"
                    }),
                    AvailableActions = JsonSerializer.Serialize(new[] {
                        new { id = "purge_sublimator", label = "Perform Water Feedline Cycle Purge", impact = "Stabilizes sublimator pressure to nominal 15.2 psi" },
                        new { id = "verify_sop_press", label = "Verify Secondary Oxygen Pack (SOP) Lockout Pin", impact = "Confirms emergency 30-minute reserve arming" },
                        new { id = "declare_no_go", label = "Abort EVA and Declare Immediate NO-GO", impact = "Unnecessary abort when within flight rule limits (-20 score)" },
                        new { id = "declare_go", label = "Poll GO for Airlock Depressurization", impact = "Authorizes flight sequence once parameters nominal" }
                    }),
                    EvaluationCriteria = JsonSerializer.Serialize(new {
                        recommendedSequence = new[] { "purge_sublimator", "verify_sop_press", "declare_go" },
                        passScore = 85
                    }),
                    SortOrder = 2
                }
            }
        };
    }

    private static Lesson CreateLesson03()
    {
        var lessonId = Guid.Parse("88888888-8888-8888-8888-888888888803");
        var exerciseId = Guid.Parse("99999999-9999-9999-9999-999999999903");

        return new Lesson
        {
            LessonId = lessonId,
            TrainingModuleId = Module03Id,
            LessonNumber = 3,
            Title = "EVA Preparation Checklists",
            Description = "Master the pre-breathe denitrogenation protocol, Quest airlock depressurization staging, tool preparation, and the rigorous flight director Go/No-Go polling process.",
            Content = "This operational lesson walks students through the multi-hour preparation timeline required before an astronaut can safely unlatch the outer thermal hatch.",
            EstimatedDurationMinutes = 60,
            SortOrder = 3,
            IsPublished = true,
            Sections = new List<LessonSection>
            {
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "1. Introduction to EVA Timelines",
                    SectionType = "introduction",
                    SortOrder = 1,
                    Content = @"### The EVA Preparation Timeline
A typical 6.5-hour spacewalk requires over 4 hours of meticulous pre-EVA procedures inside the airlock. Every action is checklist-directed to eliminate single-point human errors that could trigger decompression sickness, airlock seal failure, or tether detachment."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "2. Decompression Sickness & Pre-Breathe Protocols",
                    SectionType = "theory",
                    SortOrder = 2,
                    Content = @"### Preventing the Bends in Space
The spacecraft cabin operates at sea-level pressure ($101.3\text{ kPa}$) with 78% Nitrogen. The spacesuit operates at $29.6\text{ kPa}$ pure Oxygen. If an astronaut transitions rapidly without preparation, nitrogen gas dissolved in bodily tissues will precipitate out as micro-bubbles—causing excruciating joint pain, paralysis, or fatal embolism (**Decompression Sickness - DCS**).

#### NASA Denitrogenation Protocols:
- **Exercise Pre-Breathe:** Spacewalkers breathe 100% pure $O_2$ while cycling on a cycle ergometer at high exertion for 10 minutes to rapidly wash out tissue nitrogen.
- **Camp-out Protocol:** Astronauts seal themselves inside the Quest Equipment Lock overnight at reduced cabin pressure ($70.3\text{ kPa} / 10.2\text{ psi}$) before donning suits."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "3. Quest Airlock Preparation & Consumables Check",
                    SectionType = "deep_dive",
                    SortOrder = 3,
                    Content = @"### Staged Airlock Depressurization
The Quest Joint Airlock consists of two compartments:
1. **Equipment Lock:** Where suits are donned, batteries charged, and MetOx canisters installed.
2. **Crew Lock:** The smaller chamber that actually depressurizes to space vacuum.
- **Stage 1 (34.5 kPa / 5 psi):** The vacuum pump evacuates the Crew Lock down to 5 psi and holds for 5 minutes. The spacewalkers perform a critical suit leak audit.
- **Stage 2 (Vacuum / 0.0 kPa):** The manual cabin relief vent opens to outer space. When delta-P drops below 0.5 psi, the outer thermal hatch can be unlatched."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "4. Pre-EVA Safety Checks & The Go/No-Go Gate",
                    SectionType = "engineering_cases",
                    SortOrder = 4,
                    Content = @"### The Formal GO / NO-GO Polling Gate
Before touching the outer hatch handle, the Houston Flight Director polls all console flight controllers:
- **EVA Officer:** Suit telemetry nominal, cooling loops verified.
- **SURGEON:** Crew heart rate and biometrics stable.
- **ROBO:** Canadarm2 clear of the airlock translation cone.
- **CAPCOM:** 'EVA-1, EVA-2, Houston is GO for hatch opening.'
Only with a unanimous affirmative poll may the outer hatch be swung open."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "5. Key Takeaways & NASA Checklists",
                    SectionType = "key_takeaway",
                    SortOrder = 5,
                    Content = @"### Checklists Are Life-Critical:
- Never skip a mandatory pre-breathe step.
- An unnoticed suit leak at 5 psi will turn fatal at vacuum.
- **Reference:** NASA EVA Checklist Document *International Space Station Flight Plan Generic EVA Checklists* (JSC-48021)."
                }
            },
            QuizQuestions = new List<AssessmentQuestion>
            {
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    QuestionText = "Why must astronauts undergo an extended 100% pure oxygen pre-breathe protocol before an EVA?",
                    Options = JsonSerializer.Serialize(new[] {
                        "To supercharge red blood cells so they don't need oxygen for 4 hours",
                        "To wash out dissolved nitrogen gas from blood and tissues to prevent decompression sickness (the bends)",
                        "To sterilize the lungs of bacteria before entering the suit",
                        "To test the suit's carbon dioxide filter efficiency"
                    }),
                    CorrectAnswer = 1,
                    Explanation = "Breathing pure oxygen flushes dissolved nitrogen from the bloodstream. Without this, dropping to 29.6 kPa suit pressure causes nitrogen bubbles to form in joints and blood vessels.",
                    SortOrder = 1
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    QuestionText = "During the Quest Airlock depressurization staging, what happens at the 34.5 kPa (5.0 psi) hold point?",
                    Options = JsonSerializer.Serialize(new[] {
                        "The spacewalkers drink water and turn off suit radios",
                        "A critical spacesuit structural leak-check is conducted before committing to total vacuum",
                        "The crew removes their gloves to adjust bio-sensors",
                        "The outer thermal hatch is cracked open 2 inches"
                    }),
                    CorrectAnswer = 1,
                    Explanation = "The 5.0 psi hold verifies that the suit pressure bladder holds firm before cabin pressure drops to zero vacuum.",
                    SortOrder = 2
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    QuestionText = "Who gives the final formal authorization to open the airlock thermal hatch to space vacuum?",
                    Options = JsonSerializer.Serialize(new[] {
                        "The individual spacewalker at their own discretion",
                        "The Flight Director (FLIGHT) via CapCom after a unanimous console GO poll",
                        "The spacesuit manufacturer via email",
                        "An automated computer countdown timer"
                    }),
                    CorrectAnswer = 1,
                    Explanation = "Hatch opening requires formal permission from the NASA Flight Director through CapCom following a disciplined console poll.",
                    SortOrder = 3
                }
            },
            PracticalExercises = new List<PracticalExercise>
            {
                new()
                {
                    PracticalExerciseId = exerciseId,
                    LessonId = lessonId,
                    ExerciseNumber = 3,
                    Title = "LAB 03 – Tether Safety & Translation Envelope Challenge",
                    Scenario = "External translation sortie: You have egress the Quest Crew Lock. Your primary safety tether hook is secured to the airlock D-ring. Translate 8 meters along the Starboard CETA cart rail to Worksites S1. Maintain two-fault tether discipline and avoid snagging the umbilical cable.",
                    LearningObjective = "Practice two-fault tolerant tether rigging, observe safe translation velocity limits (< 0.3 m/s), and handle tether tension warnings.",
                    InitialConditions = JsonSerializer.Serialize(new {
                        currentPosition = "Airlock Thermal Porch",
                        targetWorksite = "Starboard Truss Segment S1",
                        tetherLengthM = 1.2,
                        maxTetherRatingM = 15.0,
                        translationSpeedLimitMs = 0.3,
                        attachedTethers = 2
                    }),
                    AvailableActions = JsonSerializer.Serialize(new[] {
                        new { id = "clip_primary_slide_wire", label = "Attach Primary Safety Hook to Truss Slide Wire", impact = "Establishes sliding restraint along the truss axis" },
                        new { id = "advance_translation", label = "Translate Hand-Over-Hand at 0.25 m/s", impact = "Safe translation within velocity limits" },
                        new { id = "sprint_translation", label = "Push Off Truss Structure at 1.2 m/s", impact = "DANGEROUS: Generates high kinetic impact risk (-30 score)" },
                        new { id = "attach_secondary_dring", label = "Engage Secondary Waist D-Ring Hook at Worksite", impact = "Secures positive two-point lock at target station" }
                    }),
                    EvaluationCriteria = JsonSerializer.Serialize(new {
                        recommendedSequence = new[] { "clip_primary_slide_wire", "advance_translation", "attach_secondary_dring" },
                        passScore = 80
                    }),
                    SortOrder = 3
                }
            }
        };
    }

    private static Lesson CreateLesson04()
    {
        var lessonId = Guid.Parse("88888888-8888-8888-8888-888888888804");
        var exerciseId = Guid.Parse("99999999-9999-9999-9999-999999999904");

        return new Lesson
        {
            LessonId = lessonId,
            TrainingModuleId = Module03Id,
            LessonNumber = 4,
            Title = "Tether and Equipment Safety",
            Description = "Investigate the physics of safety tethers, dual-point restraint rules, retractable tool tethers, and the SAFER emergency jetpack contingency system.",
            Content = "This lesson analyzes how spacewalkers prevent catastrophic detachment into orbit, inspect attachment hooks, and recover from accidental separation.",
            EstimatedDurationMinutes = 60,
            SortOrder = 4,
            IsPublished = true,
            Sections = new List<LessonSection>
            {
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "1. The Physics of Orbital Separation",
                    SectionType = "introduction",
                    SortOrder = 1,
                    Content = @"### The Danger of Floating Free
In low Earth orbit, an untethered astronaut who pushes off the space station with even $0.5\text{ m/s}$ velocity enters a different orbital trajectory. Within 30 minutes, orbital mechanics will cause the astronaut to drift kilometers away from the station. Without secondary propulsion, rescue is impossible before suit oxygen runs out."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "2. The Golden Rule of Tethers: Two-Point Restraint",
                    SectionType = "theory",
                    SortOrder = 2,
                    Content = @"### Two-Fault Tolerance Discipline
NASA EVA safety rules mandate that an astronaut must NEVER be connected by fewer than two independent restraint mechanisms when translating:
1. **Primary Safety Tether:** A 55-foot steel cable coiled inside an automatic spring-loaded reel mounted at the airlock hatch.
2. **Waist Tethers:** Dual short webbing straps with dual-action locking carabiners hooked into yellow external handrails.
3. **Transfer Protocol:** When moving from one handrail to another, the new hook must be locked and visually verified BEFORE the old hook is unlatched."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "3. Retractable Equipment Tethers (RET) for Tools",
                    SectionType = "deep_dive",
                    SortOrder = 3,
                    Content = @"### Preventing Orbital Debris Generation
Every bolt, wrench, socket, and foot restraint carried outside must be individually tethered:
- If an astronaut drops a 2-pound steel wrench, it becomes hypervelocity orbital space debris orbiting at $28,000\text{ km/h}$, posing a lethal threat to the ISS and satellites.
- Retractable Equipment Tethers (RET) feature spiral wire cables with locking clips attached to the astronaut's Mini-Workstation (MWS) chest harness."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "4. SAFER Contingency Nitrogen Jetpack",
                    SectionType = "engineering_cases",
                    SortOrder = 4,
                    Content = @"### The Simplified Aid for EVA Rescue (SAFER)
Mounted beneath the PLSS backpack is the SAFER unit:
- **Propulsion:** 24 cold-gas nitrogen thrusters delivering $3\text{ m/s}$ ($\Delta v$).
- **Autonomous Attitude Hold:** If an astronaut is knocked unconscious or sent spinning out of control, pressing the hand-controller button automatically fires thrusters to cancel pitch, roll, and yaw rotation.
- **Flight Recovery:** The astronaut uses a thumb joystick to fly back toward the station structure and grab an exterior handrail."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "5. Key Safety Takeaways",
                    SectionType = "key_takeaway",
                    SortOrder = 5,
                    Content = @"### Cardinal Flight Directives:
- Always confirm the snap-hook gate is closed and locked.
- Never wrap a tether around sharp solar array structural edges.
- SAFER is a one-shot rescue device, not a recreational jetpack."
                }
            },
            QuizQuestions = new List<AssessmentQuestion>
            {
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    QuestionText = "What is the primary operational rule when unhooking a safety tether to relocate to another handrail?",
                    Options = JsonSerializer.Serialize(new[] {
                        "Release the old hook first, drift momentarily, then grab the new rail",
                        "Secure and verify the lock on the new attachment point BEFORE unlatching the previous tether hook",
                        "Throw the tether hook across the gap to catch the next rail",
                        "Turn off suit cooling before moving hooks"
                    }),
                    CorrectAnswer = 1,
                    Explanation = "Positive two-point restraint requires the new tether hook to be locked and verified before releasing the old hook, ensuring the astronaut is never untethered.",
                    SortOrder = 1
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    QuestionText = "What is the Simplified Aid for EVA Rescue (SAFER) used for?",
                    Options = JsonSerializer.Serialize(new[] {
                        "Delivering additional drinking water to the spacewalker",
                        "A self-rescue cold-gas nitrogen jetpack allowing a detached astronaut to fly back to the station",
                        "Powering the astronaut's power tools",
                        "Pumping emergency oxygen into the airlock"
                    }),
                    CorrectAnswer = 1,
                    Explanation = "SAFER is an emergency nitrogen propulsion backpack designed solely to return an accidentally detached spacewalker back to the spacecraft structure.",
                    SortOrder = 2
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    QuestionText = "Why must every single EVA tool be tethered to the astronaut's harness at all times?",
                    Options = JsonSerializer.Serialize(new[] {
                        "To prevent tools from floating away and becoming deadly hypervelocity space debris",
                        "To ground electrical static from the solar panels",
                        "To keep tools from getting stolen by cosmonauts",
                        "Because tools are magnetic and will stick to the hull permanently"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "In orbit, a dropped tool drifts away at high speed and becomes lethal orbital debris that can collide with the ISS or other satellites at orbital velocity.",
                    SortOrder = 3
                }
            },
            PracticalExercises = new List<PracticalExercise>
            {
                new()
                {
                    PracticalExerciseId = exerciseId,
                    LessonId = lessonId,
                    ExerciseNumber = 4,
                    Title = "LAB 04 – Pistol Grip Tool Operation & Worksite Task",
                    Scenario = "External worksite P6: A radiator latch bolt needs to be tightened. You must unholster the Pistol Grip Tool (PGT), install the 7/16-inch wobble socket, program torque limit to 14.0 ft-lbs at 30 RPM, engage the bolt head, and confirm torque counter click.",
                    LearningObjective = "Select, configure, and secure the NASA Pistol Grip Tool (PGT), program operational torque limits, and manage microgravity torque reaction.",
                    InitialConditions = JsonSerializer.Serialize(new {
                        selectedTool = "Pistol Grip Tool (PGT)",
                        batteryStatus = "100%",
                        programmedTorqueFtLbs = 0,
                        boltSpecification = "Radiator Release Bolt H-2 (14 ft-lbs max)",
                        footRestraintEngaged = true
                    }),
                    AvailableActions = JsonSerializer.Serialize(new[] {
                        new { id = "clip_tool_tether", label = "Clip Retractable Tool Tether to PGT Collar Ring", impact = "Secures tool from drifting before unholstering" },
                        new { id = "set_pgt_torque_14", label = "Configure PGT: 14 ft-lbs / Multi-turn Mode / 30 RPM", impact = "Aligns tool parameters with exact bolt flight limits" },
                        new { id = "set_pgt_max_torque", label = "Configure PGT to Maximum Torque (38 ft-lbs)", impact = "DANGEROUS: High risk of shearing bolt head (-30 score)" },
                        new { id = "execute_torque_drive", label = "Engage Bolt Head and Drive Until Auto-Clutch Cutoff", impact = "Drives bolt and records torque telemetry confirmation" }
                    }),
                    EvaluationCriteria = JsonSerializer.Serialize(new {
                        recommendedSequence = new[] { "clip_tool_tether", "set_pgt_torque_14", "execute_torque_drive" },
                        passScore = 85
                    }),
                    SortOrder = 4
                }
            }
        };
    }

    private static Lesson CreateLesson05()
    {
        var lessonId = Guid.Parse("88888888-8888-8888-8888-888888888805");
        var exerciseId = Guid.Parse("99999999-9999-9999-9999-999999999905");

        return new Lesson
        {
            LessonId = lessonId,
            TrainingModuleId = Module03Id,
            LessonNumber = 5,
            Title = "Tool Handling and Surface Operations",
            Description = "Master the specialized tools of orbital construction, Articulated Portable Foot Restraints (APFR), torque reaction physics, and planetary surface sampling.",
            Content = "This lesson details the mechanics of applying force in microgravity without pushing oneself off the spacecraft, and how Apollo and Artemis astronauts sample extraterrestrial geology.",
            EstimatedDurationMinutes = 60,
            SortOrder = 5,
            IsPublished = true,
            Sections = new List<LessonSection>
            {
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "1. Torque Reaction & Newton's Third Law in Orbit",
                    SectionType = "introduction",
                    SortOrder = 1,
                    Content = @"### For Every Action, an Equal and Opposite Reaction
When a person on Earth turns a wrench to tighten a bolt, friction between shoes and the ground provides the counter-torque. In microgravity, without a rigid anchor point, attempting to turn a bolt with 20 foot-pounds of torque will simply spin the astronaut's body backwards in circles while the bolt remains stationary."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "2. The Articulated Portable Foot Restraint (APFR)",
                    SectionType = "theory",
                    SortOrder = 2,
                    Content = @"### Anchoring the Human Body
To apply torque in microgravity, astronauts use the **Articulated Portable Foot Restraint (APFR)**:
- Plugs directly into Worksites Attachment Fixtures (WIF sockets) on the ISS hull or at the tip of the Canadarm2 robotic arm.
- Features toe loops and heel clamps that lock the astronaut's spacesuit boots firmly in place.
- With feet locked, the astronaut's legs and torso absorb mechanical reaction forces, allowing heavy manual construction without drifting."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "3. The NASA Pistol Grip Tool (PGT)",
                    SectionType = "deep_dive",
                    SortOrder = 3,
                    Content = @"### Space's Smartest Cordless Drill
The Pistol Grip Tool is a microprocessor-controlled battery-powered rotary tool:
- **Torque Range:** 0.5 to 38 ft-lbs (with torque limiter clutches).
- **Turn Counting:** Counts turns to within 0.1 rotations to verify whether a hidden blind bolt has engaged its threads.
- **Data Logging:** Logs applied torque and angular velocity for post-flight mission telemetry analysis."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "4. Planetary Surface Operations (Moon & Mars)",
                    SectionType = "engineering_cases",
                    SortOrder = 4,
                    Content = @"### Geology on Lunar and Martian Terrains
Surface EVAs require different tool suites:
- **Apollo Lunar Geology Tools:** Extension handles, sample collection tongs, core drill tubes, and regolith rakes.
- **Dust Management:** Lunar dust consists of jagged, electrostatic glass shards that erode suit fabric and destroy hatch seals. Astronauts brush suits with vacuum wands before ingress."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "5. Key Takeaways & Tool Inventory Protocol",
                    SectionType = "key_takeaway",
                    SortOrder = 5,
                    Content = @"### Summary:
- Always secure feet in an APFR before applying high torque.
- Perform a strict physical tool count before closing the airlock hatch.
- Reference: NASA Reference Publication *EVA Tools Catalog* (NASA RP-1364)."
                }
            },
            QuizQuestions = new List<AssessmentQuestion>
            {
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    QuestionText = "Why will an astronaut's body spin backwards when turning a bolt in microgravity without a foot restraint?",
                    Options = JsonSerializer.Serialize(new[] {
                        "Due to Newton's Third Law (every action has an equal and opposite reaction), with no ground friction to resist counter-torque",
                        "Because of the Earth's Coriolis effect acting on the spacesuit helmet",
                        "Because space station air leaks create a vortex",
                        "Because the tool's electric battery produces magnetic repulsion"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "According to Newton's Third Law, applying rotational force without a mechanical anchor (like an APFR) transfers counter-torque to the astronaut's body, spinning them in the opposite direction.",
                    SortOrder = 1
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    QuestionText = "What unique capability does the NASA Pistol Grip Tool (PGT) have compared to ordinary terrestrial power drills?",
                    Options = JsonSerializer.Serialize(new[] {
                        "It shoots laser beams to weld titanium",
                        "It has microprocessor-controlled torque limiting, turn counting, and flight telemetry recording",
                        "It is powered by nuclear isotope pellets",
                        "It operates underwater without batteries"
                    }),
                    CorrectAnswer = 1,
                    Explanation = "The PGT contains onboard microprocessors that enforce precise torque limits, count turns to 0.1 revolution accuracy, and log all telemetry.",
                    SortOrder = 2
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    QuestionText = "What physical property of lunar regolith poses a severe hazard to spacesuits during planetary EVAs?",
                    Options = JsonSerializer.Serialize(new[] {
                        "It is radioactive and glows brightly in shadow",
                        "It consists of highly jagged, electrostatically charged volcanic glass shards that chew through seals and fabric",
                        "It turns into liquid mud when exposed to body heat",
                        "It melts spacesuit gold visors on contact"
                    }),
                    CorrectAnswer = 1,
                    Explanation = "Without wind or water erosion, lunar dust particles are razor-sharp jagged glass fragments with high electrostatic charge, rapidly abrading fabric layers and bearing seals.",
                    SortOrder = 3
                }
            },
            PracticalExercises = new List<PracticalExercise>
            {
                new()
                {
                    PracticalExerciseId = exerciseId,
                    LessonId = lessonId,
                    ExerciseNumber = 5,
                    Title = "LAB 05 – External Worksite Mission & ORU Replacement",
                    Scenario = "External flight task on Starboard Truss S3: You must extract a degraded 85-lb Avionics Controller ORU, transfer it to the temporary stowage caddy, align guide pins on the fresh replacement unit, torque down structural bolts, and return to Quest airlock before the 6-hour consumable reserve margin expires.",
                    LearningObjective = "Execute an end-to-end orbital construction mission: translate with large payload mass, anchor into APFR, seat orbital hardware, and complete telemetry verification.",
                    InitialConditions = JsonSerializer.Serialize(new {
                        missionTimerMin = 210,
                        oxygenMarginPercent = 68,
                        batteryMarginPercent = 71,
                        oruAlignmentToleranceMm = 2.0,
                        worksite = "Starboard Truss Segment S3"
                    }),
                    AvailableActions = JsonSerializer.Serialize(new[] {
                        new { id = "ingress_apfr", label = "Lock Boots into Articulated Portable Foot Restraint (APFR)", impact = "Eliminates torque reaction during heavy ORU handling" },
                        new { id = "connect_oru_tether", label = "Attach Equipment Tether to Replacement ORU Handle", impact = "Secures 85-lb payload from floating free" },
                        new { id = "align_and_seat_oru", label = "Align Guide Pins and Push ORU into Blind Blind Connector", impact = "Locks unit with audible click; green telemetry light" },
                        new { id = "torque_oru_bolts", label = "Torque 2x Primary Structural Bolts to 24 ft-lbs", impact = "Completes structural fastening within flight envelope" },
                        new { id = "ingress_airlock", label = "Release APFR and Translate Back to Quest Crew Lock", impact = "Concludes external worksite tasks safely" }
                    }),
                    EvaluationCriteria = JsonSerializer.Serialize(new {
                        recommendedSequence = new[] { "ingress_apfr", "connect_oru_tether", "align_and_seat_oru", "torque_oru_bolts", "ingress_airlock" },
                        passScore = 85
                    }),
                    SortOrder = 5
                }
            }
        };
    }

    private static Lesson CreateLesson06()
    {
        var lessonId = Guid.Parse("88888888-8888-8888-8888-888888888806");
        var exerciseId = Guid.Parse("99999999-9999-9999-9999-999999999906");

        return new Lesson
        {
            LessonId = lessonId,
            TrainingModuleId = Module03Id,
            LessonNumber = 6,
            Title = "Pre-EVA and Post-EVA Procedures",
            Description = "Master airlock ingress, controlled cabin repressurization, post-EVA spacesuit doffing, medical debriefs, and consumable replenishment for the next flight.",
            Content = "This concluding lesson examines the critical procedures that bring spacewalkers safely back inside the pressurized habitat and maintain life support readiness.",
            EstimatedDurationMinutes = 60,
            SortOrder = 6,
            IsPublished = true,
            Sections = new List<LessonSection>
            {
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "1. Airlock Ingress & Thermal Hatch Sealing",
                    SectionType = "introduction",
                    SortOrder = 1,
                    Content = @"### Returning from the Vacuum
After 6.5 hours of intense physical exertion in space, returning inside the habitat requires strict procedural precision:
- Spacewalkers ingress the Quest Crew Lock feet-first.
- All safety tethers must be unhooked from external slide wires and stowed to prevent trapping cables in the hatch seal.
- The outer hatch is swung closed and the mechanical center latch dog is rotated until tactile resistance confirms a positive vacuum-tight gasket seal."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "2. Controlled Crew Lock Repressurization",
                    SectionType = "theory",
                    SortOrder = 2,
                    Content = @"### Staged Pressure Equalization
The Crew Lock is repressurized using dry nitrogen and oxygen from habitat storage:
- **Delta-P Stage 1 (0.0 to 34.5 kPa):** Repressurization valve is opened slowly. Spacewalkers equalize ear pressure via the helmet Valsalva device.
- **Suit Doffing Check:** Once Crew Lock pressure matches the internal suit pressure ($29.6\text{ kPa}$), the suit pressure differential drops to zero, and the suit goes soft.
- **Stage 2 (34.5 to 101.3 kPa):** Equalization continues until the inner hatch delta-P is zero, allowing the Intravehicular (IV) crew member to swing the inner hatch open."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "3. Suit Doffing & Medical Deconditioning Triage",
                    SectionType = "deep_dive",
                    SortOrder = 3,
                    Content = @"### Post-Spacewalk Physical Recovery
- **Assisted Doffing:** The IV crew assists exhausted spacewalkers in unclamping glove wrist rings, opening the Hard Upper Torso (HUT) waist ring, and sliding out of the Lower Torso Assembly (LTA).
- **Physical Toll:** Spacewalkers frequently suffer subungual hematomas (fingernail bruising from glove pressure), skin chafing, and 2-3 liters of dehydration sweat.
- **Medical Check:** Flight surgeons review heart telemetry, core body temperature, and test inner ear vestibular balance."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "4. Consumables Refurbishment & Regeneration",
                    SectionType = "engineering_cases",
                    SortOrder = 4,
                    Content = @"### Preparing the EMU for the Next Spacewalk
- **Metal Oxide (MetOx) Canisters:** Removed from the suit and placed in the airlock MetOx Regenerator oven, where they are baked at $260^\circ\text{C}$ for 14 hours to drive off absorbed CO2 into the vacuum.
- **Battery Charging:** Silver-zinc or lithium-ion EMU batteries are removed and seated in battery charger assemblies.
- **Feedwater Refill:** Sublimator water reservoirs are refilled with deionized water from the Water Recovery System (WRS)."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "5. Flight Anomaly Debriefing & Documentation",
                    SectionType = "key_takeaway",
                    SortOrder = 5,
                    Content = @"### The Flight Debrief:
Every unexpected telemetry spike, stiff joint bearing, or damaged handrail is formally cataloged in the NASA EVA Anomaly Tracking System to update future spacewalk flight rules."
                }
            },
            QuizQuestions = new List<AssessmentQuestion>
            {
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    QuestionText = "Why must airlock repressurization be throttled at a controlled rate rather than flooding the chamber instantly?",
                    Options = JsonSerializer.Serialize(new[] {
                        "To prevent severe ear and sinus barotrauma (burst eardrums) in the returning astronauts",
                        "To prevent the airlock lights from blowing fuses",
                        "Because the oxygen compressor overheats if run at full speed",
                        "To give the mission control cameras time to adjust exposure"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "Rapid repressurization causes painful middle ear and sinus barotrauma. The repress rate is controlled so astronauts can swallow and clear their Eustachian tubes using the helmet Valsalva device.",
                    SortOrder = 1
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    QuestionText = "How are regenerable Metal Oxide (MetOx) carbon dioxide canisters refurbished for the next EVA?",
                    Options = JsonSerializer.Serialize(new[] {
                        "They are washed with liquid soap and tap water",
                        "They are baked in a dedicated high-temperature airlock oven (260°C) for 14 hours to vent trapped CO2",
                        "They are discarded into space after every single spacewalk",
                        "They are soaked in liquid ammonia"
                    }),
                    CorrectAnswer = 1,
                    Explanation = "MetOx canisters are regenerable. Heating them in the airlock MetOx oven to ~260°C releases captured carbon dioxide, restoring their absorption capacity.",
                    SortOrder = 2
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    QuestionText = "What physical injury is most frequently reported by astronauts following long, intense spacewalk sorties?",
                    Options = JsonSerializer.Serialize(new[] {
                        "Bone fractures in the ankles",
                        "Fingertip and fingernail bruising (subungual hematomas) from fighting pressurized glove resistance",
                        "Sunburn through the helmet visor",
                        "Frostbite on the toes"
                    }),
                    CorrectAnswer = 1,
                    Explanation = "Repetitive gripping against pressurized gloves causes intense hand fatigue, blisters, and painful subungual fingernail bruising, sometimes leading to fingernail shedding.",
                    SortOrder = 3
                }
            },
            PracticalExercises = new List<PracticalExercise>
            {
                new()
                {
                    PracticalExerciseId = exerciseId,
                    LessonId = lessonId,
                    ExerciseNumber = 6,
                    Title = "LAB 06 – Post-EVA Airlock Ingress & Mission Debrief",
                    Scenario = "Mission conclusion: Both spacewalkers are inside the Quest Crew Lock. Verify all external safety tethers are detached and clear of the hatch seal. Rotate outer hatch latch to lock. Equalize pressure to 101.3 kPa, assist with glove doffing, inspect suit seals for abrasions, and submit formal mission log.",
                    LearningObjective = "Execute post-EVA ingress checklist, monitor ear pressure equalization, perform suit glove inspection, and log mission flight anomalies.",
                    InitialConditions = JsonSerializer.Serialize(new {
                        crewLockPressureKpa = 0.0,
                        outerHatchStatus = "Closed, Latch Unlocked",
                        astronautHydrationDeficitLiters = 2.1,
                        ev1GloveStatus = "Minor outer Nomex abrasion (Palm R)",
                        ev2GloveStatus = "Nominal",
                        metoxSaturationPercent = 88
                    }),
                    AvailableActions = JsonSerializer.Serialize(new[] {
                        new { id = "latch_outer_hatch", label = "Engage Outer Hatch Center Dog Latch Mechanism", impact = "Seals hatch gasket against space vacuum" },
                        new { id = "initiate_staged_repress", label = "Initiate Staged Repressurization to 101.3 kPa", impact = "Equalizes crew lock pressure smoothly with habitat" },
                        new { id = "rapid_vent_open", label = "Dump Full Cabin Atmosphere into Vacuum", impact = "CATASTROPHIC ERROR: Breaches habitat pressure (-50 score)" },
                        new { id = "doff_gloves_and_helmet", label = "Assist Spacewalkers with Glove Doffing & Helmet Release", impact = "Frees hands and heads; allows hydration and medical check" },
                        new { id = "submit_mission_debrief", label = "Submit NASA Anomaly Tracking Flight Debrief", impact = "Records glove abrasion and mission success in Supabase" }
                    }),
                    EvaluationCriteria = JsonSerializer.Serialize(new {
                        recommendedSequence = new[] { "latch_outer_hatch", "initiate_staged_repress", "doff_gloves_and_helmet", "submit_mission_debrief" },
                        passScore = 85
                    }),
                    SortOrder = 6
                }
            }
        };
    }
}

