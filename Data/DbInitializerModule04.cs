using System.Text.Json;
using AstroBase.API.Models;
using Microsoft.EntityFrameworkCore;

namespace AstroBase.API.Data;

public static class DbInitializerModule04
{
    public static readonly Guid Module04Id = Guid.Parse("66666666-6666-6666-6666-666666666666");

    public static async Task SeedModule04Async(ApplicationDbContext context, Guid courseId)
    {
        var existingModule = await context.TrainingModules
            .Include(m => m.Lessons)
                .ThenInclude(l => l.Sections)
            .Include(m => m.Lessons)
                .ThenInclude(l => l.QuizQuestions)
            .Include(m => m.Lessons)
                .ThenInclude(l => l.PracticalExercises)
            .FirstOrDefaultAsync(m => m.ModuleNumber == 4 && m.CourseId == courseId);

        if (existingModule == null)
        {
            var module04 = new TrainingModule
            {
                TrainingModuleId = Module04Id,
                CourseId = courseId,
                ModuleNumber = 4,
                Title = "EMERGENCY RESPONSE & SAFETY",
                Description = "Learn how astronauts identify, assess and respond to emergencies in spacecraft and space habitats. Practise emergency decision-making, crew coordination, hazard management, mission control communication and evacuation through interactive training simulations.",
                Difficulty = "Intermediate / Advanced Foundation",
                EstimatedDurationMinutes = 420,
                IsPublished = true,
                CreatedAt = DateTime.UtcNow,
                Lessons = CreateModule04Lessons()
            };

            context.TrainingModules.Add(module04);
            await context.SaveChangesAsync();
        }
        else
        {
            if (existingModule.Lessons.Count < 7)
            {
                var existingLessons = existingModule.Lessons.ToList();
                context.Lessons.RemoveRange(existingLessons);
                await context.SaveChangesAsync();

                var lessons = CreateModule04Lessons();
                foreach (var l in lessons)
                {
                    l.TrainingModuleId = existingModule.TrainingModuleId;
                    context.Lessons.Add(l);
                }
                await context.SaveChangesAsync();
            }
        }
    }

    private static List<Lesson> CreateModule04Lessons()
    {
        return new List<Lesson>
        {
            CreateLesson01(),
            CreateLesson02(),
            CreateLesson03(),
            CreateLesson04(),
            CreateLesson05(),
            CreateLesson06(),
            CreateLesson07()
        };
    }

    private static Lesson CreateLesson01()
    {
        var lessonId = Guid.Parse("66666666-6666-6666-6666-666666666601");
        var exerciseId = Guid.Parse("66666666-6666-6666-6666-666666666701");

        return new Lesson
        {
            LessonId = lessonId,
            TrainingModuleId = Module04Id,
            LessonNumber = 1,
            Title = "Cabin Pressure Loss",
            Description = "Analyze the mechanics of rapid decompression versus slow micro-leaks, calculate Time of Useful Consciousness, and master module hatch isolation protocols to prevent catastrophic hull depressurization.",
            Content = "Understanding cabin pressure dynamics, barotrauma risks, leak localization techniques, and emergency hatch sealing.",
            EstimatedDurationMinutes = 60,
            SortOrder = 1,
            IsPublished = true,
            Sections = new List<LessonSection>
            {
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "1. Introduction & Physics of Spacecraft Decompression",
                    SectionType = "introduction",
                    SortOrder = 1,
                    Content = @"### Fundamentals of Spacecraft Depressurization
A spacecraft habitat operates at approximately $101.3\text{ kPa}$ ($14.7\text{ psi}$), surrounded by the hard vacuum of space ($10^{-10}\text{ Torr}$). Any breach in the pressure hull creates an choked gas orifice where air escapes at sonic velocity.

#### Decompression Classifications:
1. **Rapid Decompression (Explosive or Catastrophic):** Occurs in $<0.5$ seconds when a large breach occurs. Results in lung overexpansion if exhalation is restricted, acute hypoxia, and rapid cabin chill.
2. **Slow / Micro-Leaks:** Decay rates of $<0.1\text{ kPa/hr}$ often caused by seal degradation or micrometeoroid pitting. Detected via delta-P tracking over orbital cycles."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "2. Time of Useful Consciousness (TUC) & Physiological Limits",
                    SectionType = "physiology",
                    SortOrder = 2,
                    Content = @"### Human Tolerance to Rapid Pressure Decay
As cabin pressure falls below $47\text{ kPa}$ (equivalent to $6,000\text{ m}$ / $20,000\text{ ft}$), arterial oxygen saturation drops precipitously.

| Cabin Pressure | Equivalent Altitude | Time of Useful Consciousness (TUC) |
|---|---|---|
| $101.3\text{ kPa}$ | Sea Level | Unlimited |
| $70.0\text{ kPa}$ | $3,000\text{ m}$ | Hours (Mild headache) |
| $45.0\text{ kPa}$ | $6,000\text{ m}$ | 5 to 10 Minutes |
| $30.0\text{ kPa}$ | $9,000\text{ m}$ | 45 to 75 Seconds |
| $<15.0\text{ kPa}$ | $>12,000\text{ m}$ | 9 to 12 Seconds |

> [!CRITICAL]
> The primary emergency priority during a rapid depress is **Life Safety**: crew members must immediately don Emergency Quick-Don Oxygen Masks before attempting to troubleshoot or locate hull punctures."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "3. Emergency Hatch Isolation Protocols",
                    SectionType = "procedures",
                    SortOrder = 3,
                    Content = @"### Sequential Module Containment
To save the habitat and crew, the punctured module must be isolated before total cabin pressure drops below the abort threshold ($70.0\text{ kPa}$):
1. **Silence Master Alarm:** Clear acoustic clutter to allow voice communication.
2. **Don Emergency Masks:** Positive-pressure 100% O2 delivery.
3. **Muster at Safe Haven:** Verify all crew members accounted for.
4. **Isolate Compartment Hatches:** Progressively close interconnecting module hatches starting from the suspect module.
5. **Check Delta-P Across Hatch:** If the isolated module gauge shows falling pressure while the safe core holds steady, the leak is successfully contained."
                }
            },
            QuizQuestions = new List<AssessmentQuestion>
            {
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 1,
                    QuestionText = "In a sudden rapid decompression event, what is the absolute first action an astronaut must take?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "Search the module for the puncture sound using an ultrasonic detector",
                        "Immediately don an Emergency Quick-Don Oxygen Mask",
                        "Radio Mission Control to report the pressure decline rate",
                        "Manually equalize pressure between all station compartments"
                    }),
                    CorrectAnswer = 1,
                    Explanation = "Life Safety is the first priority. Time of useful consciousness at low pressures is measured in seconds; astronauts must protect their oxygenation before attempting diagnosis or hull repair.",
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 2,
                    QuestionText = "At what cabin pressure threshold does human Time of Useful Consciousness (TUC) drop to approximately 9 to 12 seconds?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "Below 15.0 kPa",
                        "At 70.0 kPa",
                        "At 85.0 kPa",
                        "Below 55.0 kPa"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "Below 15.0 kPa (equivalent to over 12,000 meters altitude), alveolar oxygen tension drops below venous oxygen levels, causing circulation to strip oxygen from the brain in 9-12 seconds.",
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 3,
                    QuestionText = "How do crew members confirm which module has suffered a hull puncture during sequential hatch isolation?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "By feeling the air draft with an open hand against the hatch seal",
                        "By observing differential pressure (Delta-P) gauges across isolated bulkhead hatches",
                        "By venting the entire station to vacuum and checking telemetry",
                        "By extinguishing cabin lights and looking for space daylight through holes"
                    }),
                    CorrectAnswer = 1,
                    Explanation = "Bulkhead hatch Delta-P gauges indicate pressure differentials. When the leaking module is sealed, its side drops towards vacuum while the remaining habitat pressure stabilizes.",
                }
            },
            PracticalExercises = new List<PracticalExercise>
            {
                new()
                {
                    PracticalExerciseId = exerciseId,
                    LessonId = lessonId,
                    ExerciseNumber = 1,
                    Title = "LAB 01 – Rapid Cabin Pressure Loss in Node 2 (Harmony)",
                    Scenario = "A micrometeoroid strike causes rapid pressure loss in Node 2. Follow emergency flight rules to silence alarms, don masks, isolate hatches, and verify cabin stabilization.",
                    LearningObjective = "Execute rapid depressurization response procedures and isolate module hatches to preserve habitat integrity.",
                    InitialConditions = "{\"cabinPressureKpa\": 89.2, \"leakRate\": -1.8, \"alarmActive\": true}",
                    AvailableActions = "[\"SILENCE_ALARM\", \"DON_MASK\", \"LOCALIZE_LEAK\", \"SEAL_HATCH\", \"CONFIRM_PRESSURE_STABLE\"]",
                    EvaluationCriteria = "{\"minPressureKpa\": 75.0, \"requiredActions\": [\"SILENCE_ALARM\", \"DON_MASK\", \"SEAL_HATCH\"]}",
                    SortOrder = 1
                }
            }
        };
    }

    private static Lesson CreateLesson02()
    {
        var lessonId = Guid.Parse("66666666-6666-6666-6666-666666666602");
        var exerciseId = Guid.Parse("66666666-6666-6666-6666-666666666702");

        return new Lesson
        {
            LessonId = lessonId,
            TrainingModuleId = Module04Id,
            LessonNumber = 2,
            Title = "Oxygen Leaks and Atmosphere Enrichment",
            Description = "Study the critical dangers of elevated oxygen concentrations, flammability limits, high-pressure distribution manifold failures, and dilution procedures using inert nitrogen purge.",
            Content = "Understanding oxygen enrichment risks, Apollo 1 safety lessons, high-pressure line isolation, and emergency atmospheric composition balancing.",
            EstimatedDurationMinutes = 60,
            SortOrder = 2,
            IsPublished = true,
            Sections = new List<LessonSection>
            {
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "1. The Oxygen Enrichment Paradox",
                    SectionType = "theory",
                    SortOrder = 1,
                    Content = @"### Atmospheric Flammability Dynamics
While oxygen is vital for human metabolism ($21.3\text{ kPa}$ nominal partial pressure), excessive oxygen concentrations turn common materials into explosive fire hazards.

#### Flight Rule Thresholds:
- **Nominal Cabin O2:** $20.9\% \text{ to } 21.8\%$ (Total cabin pressure $101.3\text{ kPa}$).
- **Caution Limit:** $>23.5\% \text{ O}_2$. Non-metallic materials ignite with significantly less energy.
- **Critical Flammability Abort:** $>24.1\% \text{ O}_2$. Flame propagation velocity increases exponentially; materials rated 'flame-retardant' burn vigorously."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "2. High-Pressure O2 Manifold Architecture",
                    SectionType = "engineering",
                    SortOrder = 2,
                    Content = @"### Hardware & Isolation Points
Oxygen is stored in external cryogenic tanks and delivered through high-pressure lines ($13.8\text{ MPa}$ / $2000\text{ psi}$) to the Oxygen Generation Assembly (OGA).
- **Rupture Vulnerability:** A single pinhole rupture in an oxygen line can release hundreds of liters of pure O2 gas into the cabin within minutes.
- **Isolation Valve Matrix:** Fast-acting solenoid valves and manual quarter-turn shutoff valves located at module bulkheads allow instantaneous line isolation."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "3. Emergency Dilution & Venting Procedures",
                    SectionType = "procedures",
                    SortOrder = 3,
                    Content = @"### Corrective Action Protocol
1. **Stop the Source:** Isolate O2 supply line valves and shut down electrolyzer stacks.
2. **Vent Line to Vacuum:** Dump residual line pressure through overboard relief ports.
3. **Inert Gas Dilution:** Inject gaseous nitrogen ($N_2$) into the compartment to depress the oxygen fraction below $21.5\%$.
4. **Ventilation Circulation:** Run scrubbers to homogenize cabin gas without creating static electrical sparks."
                }
            },
            QuizQuestions = new List<AssessmentQuestion>
            {
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 1,
                    QuestionText = "What is the critical cabin oxygen concentration threshold above which materials normally considered fire-retardant burn vigorously?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "Above 24.1%",
                        "Above 18.5%",
                        "Above 35.0%",
                        "Above 50.0%"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "Under standard space station flight rules, oxygen concentrations above 24.1% represent an acute critical flammability hazard where combustion thresholds are drastically lowered.",
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 2,
                    QuestionText = "When an oxygen leak occurs in a closed habitat, which gas is injected to dilute the oxygen fraction back to safe levels?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "Carbon Dioxide (CO2)",
                        "Pure Nitrogen (N2)",
                        "Helium (He)",
                        "Argon (Ar)"
                    }),
                    CorrectAnswer = 1,
                    Explanation = "Gaseous nitrogen (N2) is the primary inert diluent in Earth-normal spacecraft atmospheres and is used to rapidly lower oxygen percentages without creating toxic byproducts.",
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 3,
                    QuestionText = "Why must crew avoid turning electrical switches on or off in an oxygen-enriched cabin?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "It will trip the solar array converters",
                        "Electrical arc or micro-sparks from switch contacts can immediately ignite materials in enriched oxygen",
                        "Switching decreases battery voltage",
                        "Switches freeze in oxygen atmospheres"
                    }),
                    CorrectAnswer = 1,
                    Explanation = "In oxygen-enriched atmospheres, tiny electrical contact sparks possess enough energy to ignite surrounding insulation or clothing.",
                }
            },
            PracticalExercises = new List<PracticalExercise>
            {
                new()
                {
                    PracticalExerciseId = exerciseId,
                    LessonId = lessonId,
                    ExerciseNumber = 2,
                    Title = "LAB 02 – High-Pressure Oxygen Distribution Manifold Leak",
                    Scenario = "An O2 line rupture in the Destiny Laboratory is driving cabin oxygen concentration above 25%. Isolate valves, vent lines, and inject nitrogen to eliminate flammability hazards.",
                    LearningObjective = "Diagnose oxygen enrichment anomalies and execute manifold valve isolation and inert gas dilution protocols.",
                    InitialConditions = "{\"oxygenPercent\": 25.4, \"cabinPressureKpa\": 104.5, \"valveIsolated\": false}",
                    AvailableActions = "[\"SHUTDOWN_OGA\", \"ISOLATE_O2_VALVE\", \"VENT_LINE_VACUUM\", \"INJECT_NITROGEN_DILUTION\", \"VERIFY_O2_SAFE\"]",
                    EvaluationCriteria = "{\"maxOxygenPercent\": 21.5, \"requiredActions\": [\"ISOLATE_O2_VALVE\", \"INJECT_NITROGEN_DILUTION\"]}",
                    SortOrder = 2
                }
            }
        };
    }

    private static Lesson CreateLesson03()
    {
        var lessonId = Guid.Parse("66666666-6666-6666-6666-666666666603");
        var exerciseId = Guid.Parse("66666666-6666-6666-6666-666666666703");

        return new Lesson
        {
            LessonId = lessonId,
            TrainingModuleId = Module04Id,
            LessonNumber = 3,
            Title = "Fire and Smoke Emergencies",
            Description = "Master the unique physics of microgravity flames, optical and obscuration smoke detection systems, ventilation shutdown tactics, and post-fire toxic atmosphere decontamination.",
            Content = "Microgravity combustion dynamics, extinguishing agent deployment, ventilation isolation, and toxic gas scrubbing.",
            EstimatedDurationMinutes = 60,
            SortOrder = 3,
            IsPublished = true,
            Sections = new List<LessonSection>
            {
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "1. Microgravity Combustion Physics",
                    SectionType = "physics",
                    SortOrder = 1,
                    Content = @"### How Fire Behaves in Weightlessness
On Earth, hot air rises due to buoyancy, drawing fresh oxygen into the flame base and creating the classic teardrop flame shape.

In microgravity ($10^{-6}\text{ g}$):
- **No Natural Buoyancy:** Hot combustion gases do not rise away from the fuel source.
- **Spherical Flames:** Flames form quiescent spheres and burn at lower temperatures, often virtually invisible in blue light.
- **Ventilation Feeding:** Active spacecraft ventilation loops deliver fresh oxidizer directly to the smoldering zone, acting like an artificial bellows."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "2. Extinguishing Agents in Confined Habitats",
                    SectionType = "engineering",
                    SortOrder = 2,
                    Content = @"### Fire Suppression Technology
Traditional chemical fire extinguishers (e.g., standard Halon or dry powder) are toxic or generate fine abrasive dust that destroys avionics and life-support filters in microgravity.

#### Spaceflight Approved Systems:
- **Fine Water Mist (PFE):** Atomized water micro-droplets ($<50\mu\text{m}$) absorb heat through rapid vaporization without drowning electronics.
- **Carbon Dioxide ($CO_2$):** Displaces oxygen within enclosed avionics racks via dedicated fire ports.
- **Nitrogen Flooding:** Used for sealed experiment lockers."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "3. Post-Fire Atmosphere Decontamination",
                    SectionType = "procedures",
                    SortOrder = 3,
                    Content = @"### Toxic Gas Scrubbing
Combustion in a closed capsule generates lethal concentrations of Carbon Monoxide ($CO$), Hydrogen Cyanide ($HCN$), and hydrochloric acid aerosols.
1. Crew must keep emergency masks on until atmosphere sampling confirms safety.
2. The Emergency Toxic Atmosphere Scrubber (ETAS) uses activated charcoal and catalytic oxidizers to neutralize smoke combustion products."
                }
            },
            QuizQuestions = new List<AssessmentQuestion>
            {
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 1,
                    QuestionText = "Why must spacecraft Inter-Module Ventilation (IMV) fans be immediately shut down during an in-cabin fire?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "To prevent electrical overcurrent in the battery banks",
                        "Because forced ventilation acts as an artificial bellows, feeding oxygen into the fire and spreading smoke between modules",
                        "To make the cabin cold enough to freeze the flame",
                        "To allow sound waves to extinguish the fire"
                    }),
                    CorrectAnswer = 1,
                    Explanation = "Without gravity-driven buoyancy, microgravity flames self-extinguish as combustion products smother the fuel unless forced ventilation fans blow fresh oxygen across the fire.",
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 2,
                    QuestionText = "Why are standard dry-chemical powder fire extinguishers forbidden inside spacecraft crew cabins?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "They are too heavy for rocket launch",
                        "Airborne chemical dust will circulate through the microgravity cabin, blinding astronauts and permanently ruining avionics and air scrubbers",
                        "Dry powder catches fire in space",
                        "They attract cosmic radiation"
                    }),
                    CorrectAnswer = 1,
                    Explanation = "Fine abrasive chemical powder in weightlessness never settles to the floor; it remains suspended indefinitely, clogging filtration filters and destroying electrical contacts.",
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 3,
                    QuestionText = "What two primary toxic gases generated by electrical combustion present the greatest immediate threat to astronaut respiration?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "Carbon Monoxide (CO) and Hydrogen Cyanide (HCN)",
                        "Helium (He) and Argon (Ar)",
                        "Pure Nitrogen (N2) and Water Vapor (H2O)",
                        "Methane (CH4) and Hydrogen (H2)"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "Burning wire harnesses, conformal coatings, and plastics produce high concentrations of lethal Carbon Monoxide and Hydrogen Cyanide, which require dedicated catalytic scrubbers.",
                }
            },
            PracticalExercises = new List<PracticalExercise>
            {
                new()
                {
                    PracticalExerciseId = exerciseId,
                    LessonId = lessonId,
                    ExerciseNumber = 3,
                    Title = "LAB 03 – Electrical Fire and Smoke in Destiny Avionics Rack",
                    Scenario = "Dense smoke is detected in Destiny Avionics Rack AR-3. Silence alarms, cut power, shut down ventilation loops, discharge the extinguisher, and engage toxic scrubbers.",
                    LearningObjective = "Execute spacecraft fire response procedures, isolate ventilation circuits, discharge extinguishers, and scrub toxic combustion byproducts.",
                    InitialConditions = "{\"smokeObscuration\": 48.0, \"temperatureC\": 34.6, \"ventilationActive\": true}",
                    AvailableActions = "[\"SILENCE_ALARM\", \"DON_MASK\", \"CUT_RACK_POWER\", \"SHUTDOWN_VENTILATION\", \"DISCHARGE_EXTINGUISHER\", \"ENGAGE_TOXIC_SCRUBBER\"]",
                    EvaluationCriteria = "{\"maxSmokeObscuration\": 5.0, \"requiredActions\": [\"SHUTDOWN_VENTILATION\", \"DISCHARGE_EXTINGUISHER\", \"ENGAGE_TOXIC_SCRUBBER\"]}",
                    SortOrder = 3
                }
            }
        };
    }

    private static Lesson CreateLesson04()
    {
        var lessonId = Guid.Parse("66666666-6666-6666-6666-666666666604");
        var exerciseId = Guid.Parse("66666666-6666-6666-6666-666666666704");

        return new Lesson
        {
            LessonId = lessonId,
            TrainingModuleId = Module04Id,
            LessonNumber = 4,
            Title = "Radiation Exposure Events",
            Description = "Understand cosmic radiation hazards, differentiate Solar Particle Events from Galactic Cosmic Rays, configure storm shelters using hydrogenous mass, and manage crew dosimetry.",
            Content = "Space radiation environments, SPE advance warning, storm shelter configuration, and personal dosimeter tracking.",
            EstimatedDurationMinutes = 60,
            SortOrder = 4,
            IsPublished = true,
            Sections = new List<LessonSection>
            {
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "1. Space Radiation Environments",
                    SectionType = "science",
                    SortOrder = 1,
                    Content = @"### Sources of Ionizing Space Radiation
Astronauts are exposed to two major radiation sources beyond Earth's dense atmospheric shield:
1. **Galactic Cosmic Rays (GCRs):** High-energy relativistic atomic nuclei (HZE ions) originating from outside the solar system. Chronic, highly penetrating, and difficult to shield.
2. **Solar Particle Events (SPEs):** Intense fluxes of protons ($10\text{ to } 500\text{ MeV}$) ejected during coronal mass ejections. Acute, episodic, and potentially lethal without shielding."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "2. Shielding Physics & Hydrogenous Materials",
                    SectionType = "engineering",
                    SortOrder = 2,
                    Content = @"### Why Water and Plastics Beat Heavy Metals
In space radiation protection, heavy metals (like lead) produce dangerous secondary bremsstrahlung X-rays and nuclear spallation fragments when struck by high-energy protons.

#### Optimal Shielding Materials:
- **Water ($H_2O$):** High concentration of low-mass hydrogen nuclei absorbs proton kinetic energy efficiently without secondary fragmentation.
- **Polyethylene ($CH_2$):** Dense hydrocarbon plastics used in crew sleep quarters.
- **Food & Wet Cargo:** Strategically stacked around storm shelter bulkheads."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "3. Storm Shelter Configuration Protocol",
                    SectionType = "procedures",
                    SortOrder = 3,
                    Content = @"### Solar Storm Action Plan
Upon receiving Space Weather Prediction Center warnings ($T-45\text{ mins}$):
1. Broadcast radiation advisory to all modules.
2. Position water wall bladders and wet waste bags along the hull vector facing the Sun.
3. Muster all crew members inside the heavily shielded Service Module core.
4. Verify personal electronic dosimeter (CPDS/TEPC) real-time readings."
                }
            },
            QuizQuestions = new List<AssessmentQuestion>
            {
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 1,
                    QuestionText = "Why is water ($H_2O$) or polyethylene preferred over lead ($Pb$) for shielding against solar proton events in spacecraft?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "Lead is too expensive to manufacture",
                        "High-energy protons hitting heavy atomic nuclei like lead create dangerous secondary radiation and fragment spallation, whereas hydrogen absorbs energy cleanly",
                        "Water repels magnetic fields",
                        "Lead dissolves in space vacuum"
                    }),
                    CorrectAnswer = 1,
                    Explanation = "Low atomic weight materials rich in hydrogen (such as water and hydrocarbons) are optimal proton moderators and minimize secondary nuclear fragmentation and bremsstrahlung radiation.",
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 2,
                    QuestionText = "What is the typical advance warning time provided by space weather satellites prior to the main proton shockwave arrival from a Coronal Mass Ejection?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "Less than 3 seconds",
                        "30 minutes to several hours",
                        "Exactly 2 weeks",
                        "No warning is ever possible"
                    }),
                    CorrectAnswer = 1,
                    Explanation = "Solar flares emit electromagnetic radiation (arriving in 8.3 minutes), while high-energy coronal mass ejection protons travel slower, giving flight controllers 30 minutes to hours of advance notice.",
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 3,
                    QuestionText = "What device do astronauts carry to continuously record their personal accumulated ionizing radiation dose in real-time?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "Barometric Altimeter",
                        "Personal Electronic Dosimeter (PED / TEPC)",
                        "Microbial Swab Kit",
                        "Infrared Thermometer"
                    }),
                    CorrectAnswer = 1,
                    Explanation = "Personal Electronic Dosimeters (such as Tissue Equivalent Proportional Counters) provide real-time telemetry on cumulative millisievert (mSv) dose absorbed by tissue.",
                }
            },
            PracticalExercises = new List<PracticalExercise>
            {
                new()
                {
                    PracticalExerciseId = exerciseId,
                    LessonId = lessonId,
                    ExerciseNumber = 4,
                    Title = "LAB 04 – Extreme Solar Particle Event (SPE) Shielding Alert",
                    Scenario = "A Class X9 solar flare has generated high-energy proton flux. Configure the station storm shelter with water-wall bladders and muster all crew inside before shockwave arrival.",
                    LearningObjective = "Implement space weather radiation shelter protocols and configure hydrogenous shielding barriers.",
                    InitialConditions = "{\"radiationDoseRateMicroSvHr\": 3450.0, \"shelterConfigured\": false}",
                    AvailableActions = "[\"ACKNOWLEDGE_ALERT\", \"DEPLOY_WATER_WALLS\", \"POSITION_POLYETHYLENE_CARGO\", \"MUSTER_CREW_STORM_SHELTER\", \"CALIBRATE_DOSIMETERS\"]",
                    EvaluationCriteria = "{\"maxDoseRateInsideShelter\": 100.0, \"requiredActions\": [\"DEPLOY_WATER_WALLS\", \"MUSTER_CREW_STORM_SHELTER\"]}",
                    SortOrder = 4
                }
            }
        };
    }

    private static Lesson CreateLesson05()
    {
        var lessonId = Guid.Parse("66666666-6666-6666-6666-666666666605");
        var exerciseId = Guid.Parse("66666666-6666-6666-6666-666666666705");

        return new Lesson
        {
            LessonId = lessonId,
            TrainingModuleId = Module04Id,
            LessonNumber = 5,
            Title = "Equipment Malfunctions and Systems Failure",
            Description = "Diagnose critical subsystem failures across thermal loops, electrical power distribution buses, and avionics multiplexers, and execute load shedding and cross-tie backups.",
            Content = "Subsystem redundancy doctrines, fault detection and isolation (FDIR), emergency load shedding, and bus cross-ties.",
            EstimatedDurationMinutes = 60,
            SortOrder = 5,
            IsPublished = true,
            Sections = new List<LessonSection>
            {
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "1. Spacecraft Fault Isolation & Redundancy Doctrines",
                    SectionType = "architecture",
                    SortOrder = 1,
                    Content = @"### One-Fault-Tolerant vs Two-Fault-Tolerant Systems
All life-critical systems on human spacecraft are engineered with dual or triple redundancy ($N+1$ or $N+2$):
- **Fail-Operational (FO):** Following a primary failure, the system automatically transitions to a secondary backup without interrupting crew life support.
- **Fail-Safe (FS):** Following a secondary failure, the system transitions into a passive safe mode to prevent catastrophic loss of vehicle."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "2. Active Thermal Control System (ATCS) Malfunctions",
                    SectionType = "engineering",
                    SortOrder = 2,
                    Content = @"### Consequences of Coolant Pump Stoppage
Heat produced by avionics computers, solar array controllers, and crew metabolism must be rejected to space via external ammonia radiator loops.
- **Thermal Runaway:** If an ammonia pump trips, cabin electronics overheat within 10–15 minutes, triggering emergency automated shutdowns.
- **Cross-Tie Procedure:** Opening the interface heat exchanger bypass valve allows the surviving coolant loop to absorb heat from both channels."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "3. Emergency Electrical Load Shedding",
                    SectionType = "procedures",
                    SortOrder = 3,
                    Content = @"### Power Conservation Under Bus Failure
When a main power channel (e.g., Main Bus B) trips:
1. Immediately execute Emergency Load Shed (turn off science centrifuges, exercise treadmills, gloveboxes).
2. Isolate faulty bus circuit breakers to prevent cascaded battery drain.
3. Close the bus tie contactor to bridge essential flight computers to Main Bus A."
                }
            },
            QuizQuestions = new List<AssessmentQuestion>
            {
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 1,
                    QuestionText = "What does the aerospace term 'Fail-Operational / Fail-Safe' mean for life-critical spacecraft subsystems?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "The system cannot fail under any circumstances",
                        "The system continues operating normally after one major failure, and achieves safe shutdown after a second failure",
                        "The system requires manual repair before it can restart",
                        "The system automatically ejects the affected module"
                    }),
                    CorrectAnswer = 1,
                    Explanation = "Fail-Operational / Fail-Safe guarantees that the loss of a single pump, bus, or valve does not degrade life support, and a subsequent failure still preserves crew survival.",
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 2,
                    QuestionText = "If an external ammonia thermal cooling pump fails, why must the crew quickly shed electrical loads?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "To prevent solar arrays from generating too much voltage",
                        "To reduce the heat generated by electronics before avionics reach thermal shutdown thresholds",
                        "To recharge emergency spacesuit batteries",
                        "To conserve nitrogen gas"
                    }),
                    CorrectAnswer = 1,
                    Explanation = "Every watt of electrical power consumed inside the habitat turns into heat. Without active coolant flow, non-essential electrical equipment must be turned off to keep flight computers within thermal limits.",
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 3,
                    QuestionText = "What electrical switching action enables power from one healthy main bus to supply essential avionics on a failed bus channel?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "Closing the Bus Tie / Cross-Tie Contactor Relay",
                        "Disconnecting all solar arrays",
                        "Shorting the ground wire to the spacecraft hull",
                        "Draining the secondary battery"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "Cross-tie contactor relays allow flight controllers to route electrical power from an operational power channel to vital avionics on an unpowered bus.",
                }
            },
            PracticalExercises = new List<PracticalExercise>
            {
                new()
                {
                    PracticalExerciseId = exerciseId,
                    LessonId = lessonId,
                    ExerciseNumber = 5,
                    Title = "LAB 05 – Dual Ammonia Thermal Loop & Main Bus Fault",
                    Scenario = "External Thermal Loop B pump trips and Bus B circuit breakers pop. Execute emergency load shed, cross-tie electrical buses, and start the auxiliary cooling pump.",
                    LearningObjective = "Diagnose thermal and electrical subsystem failures, execute load shed protocols, and cross-tie redundant channels.",
                    InitialConditions = "{\"busBPower\": false, \"coolingLoopNominal\": false, \"tempC\": 29.8}",
                    AvailableActions = "[\"SILENCE_ALARM\", \"EXECUTE_LOAD_SHED\", \"ISOLATE_BUS_B\", \"ENGAGE_BUS_CROSSTIE\", \"START_AUX_COOLING_PUMP\", \"VERIFY_THERMAL_EQUILIBRIUM\"]",
                    EvaluationCriteria = "{\"maxAvionicsTempC\": 22.0, \"requiredActions\": [\"EXECUTE_LOAD_SHED\", \"ENGAGE_BUS_CROSSTIE\", \"START_AUX_COOLING_PUMP\"]}",
                    SortOrder = 5
                }
            }
        };
    }

    private static Lesson CreateLesson06()
    {
        var lessonId = Guid.Parse("66666666-6666-6666-6666-666666666606");
        var exerciseId = Guid.Parse("66666666-6666-6666-6666-666666666706");

        return new Lesson
        {
            LessonId = lessonId,
            TrainingModuleId = Module04Id,
            LessonNumber = 6,
            Title = "Medical Emergency Scenarios",
            Description = "Manage critical medical events in microgravity: trauma stabilization, severe decompression sickness (bends), cardiac dysrhythmias, telemedicine with flight surgeons, and hyperbaric treatments.",
            Content = "Zero-g medical physiology, CHeCS equipment, decompression sickness protocols, and telemedicine operations.",
            EstimatedDurationMinutes = 60,
            SortOrder = 6,
            IsPublished = true,
            Sections = new List<LessonSection>
            {
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "1. Microgravity Medical Challenges",
                    SectionType = "medicine",
                    SortOrder = 1,
                    Content = @"### Physics of Zero-g First Aid
Standard terrestrial medical procedures require significant adaptation in space:
- **CPR in Microgravity:** Rescuers cannot use their body weight to perform chest compressions. They must use the **Handstand Technique** (feet braced against the opposite ceiling bulkhead) or body restraint straps.
- **Fluid & Blood Dynamics:** Fluids do not pool; surface tension causes blood and vomit to cling in domes over faces and airways, creating acute aspiration hazards."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "2. Decompression Sickness (DCS) & Hyperbaric Treatment",
                    SectionType = "clinical",
                    SortOrder = 2,
                    Content = @"### Post-EVA Bends Management
Transitioning from habitat pressure ($101.3\text{ kPa}$) to spacesuit pressure ($29.6\text{ kPa}$) can cause supersaturated dissolved nitrogen gas to come out of solution, forming bubbles in blood vessels and joints.
- **Type I (Mild):** Joint pain ('the bends') and skin mottling.
- **Type II (Severe/Neurological):** Motor weakness, vision loss, lung chokes.
- **Treatment:** Immediate administration of 100% normobaric oxygen via high-flow aviator mask, followed by airlock overpressurization or Gamow hyperbaric bag recompression."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "3. Telemedicine Loop with Mission Control Flight Surgeon",
                    SectionType = "telemedicine",
                    SortOrder = 3,
                    Content = @"### Clinical Command Chain
The designated Crew Medical Officer (CMO) establishes an encrypted Space-to-Ground Medical Loop (SG-Med):
1. Transmit vital telemetry: Pulse oximetry ($SpO_2$), 12-lead ECG, blood pressure, and pupillary response.
2. The Flight Surgeon in Houston directs pharmaceutical administration and invasiveness level.
3. If condition deteriorates beyond aboard capabilities, an Emergency Return Abort is authorized."
                }
            },
            QuizQuestions = new List<AssessmentQuestion>
            {
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 1,
                    QuestionText = "How must a rescuer adapt chest compressions (CPR) in microgravity where body weight cannot provide downward force?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "Compressions cannot be performed in weightlessness",
                        "By bracing feet against the opposite cabin bulkhead or strapping both rescuer and patient to the medical restraint board",
                        "By pushing the patient rapidly against a wall",
                        "By increasing cabin atmospheric pressure"
                    }),
                    CorrectAnswer = 1,
                    Explanation = "Without gravity, pushing down on a patient pushes the rescuer backwards. Rescuers brace their feet against opposing structure or use waist restraint straps to transfer mechanical force.",
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 2,
                    QuestionText = "What is the immediate primary treatment for an astronaut exhibiting acute Type II Decompression Sickness (the bends) post-EVA?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "Administration of 100% high-flow oxygen via mask and preparation for hyperbaric recompression",
                        "Immediate return to vacuum outside the spacecraft",
                        "Cold water immersion therapy",
                        "Drinking carbonated beverages"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "Breathing 100% oxygen eliminates ambient nitrogen from inspired gas, creating an alveolar nitrogen gradient that washes nitrogen bubbles out of bodily tissues.",
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 3,
                    QuestionText = "Why do body fluids and blood represent an acute airway threat during medical resuscitation in microgravity?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "Blood boils instantly in spacecraft cabins",
                        "Without gravity, fluids form adhering domes over the patient's mouth and nose due to surface tension instead of draining away",
                        "Fluids turn into solid ice",
                        "Body fluids repel medical tape"
                    }),
                    CorrectAnswer = 1,
                    Explanation = "Surface tension dominates fluid behavior in microgravity, causing fluids to adhere to facial tissue and block airways, requiring active continuous suctioning.",
                }
            },
            PracticalExercises = new List<PracticalExercise>
            {
                new()
                {
                    PracticalExerciseId = exerciseId,
                    LessonId = lessonId,
                    ExerciseNumber = 6,
                    Title = "LAB 06 – Severe Decompression Sickness (DCS) / Bends Post-EVA",
                    Scenario = "Astronaut Elena Rostova exhibits acute joint pain and hypoxia following an EVA. Secure the patient, administer 100% O2, coordinate with Flight Surgeon, and prepare hyperbaric recompression.",
                    LearningObjective = "Stabilize spaceflight medical casualties and execute decompression sickness response and telemedicine protocols.",
                    InitialConditions = "{\"dcsSymptoms\": true, \"oxygenMaskEquipped\": false, \"spo2\": 92.0}",
                    AvailableActions = "[\"SECURE_MEDICAL_RESTRAINT\", \"ADMINISTER_HIGH_O2\", \"MEASURE_VITALS\", \"TELEMEDICINE_FLIGHT_SURGEON\", \"ADMINISTER_IV_FLUIDS\", \"INITIATE_HYPERBARIC_PROTOCOL\"]",
                    EvaluationCriteria = "{\"minSpO2\": 98.0, \"requiredActions\": [\"SECURE_MEDICAL_RESTRAINT\", \"ADMINISTER_HIGH_O2\", \"TELEMEDICINE_FLIGHT_SURGEON\"]}",
                    SortOrder = 6
                }
            }
        };
    }

    private static Lesson CreateLesson07()
    {
        var lessonId = Guid.Parse("66666666-6666-6666-6666-666666666607");
        var exerciseId = Guid.Parse("66666666-6666-6666-6666-666666666707");

        return new Lesson
        {
            LessonId = lessonId,
            TrainingModuleId = Module04Id,
            LessonNumber = 7,
            Title = "Emergency Communication and Evacuation",
            Description = "Master distress calling protocols (MAYDAY / PAN-PAN), emergency safe-haven sheltering, catastrophic station evacuation, return spacecraft ingress, and rapid undocking procedures.",
            Content = "Emergency radio protocols, safe haven architecture, crew muster accountability, and emergency spacecraft egress.",
            EstimatedDurationMinutes = 60,
            SortOrder = 7,
            IsPublished = true,
            Sections = new List<LessonSection>
            {
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "1. Distress Calling & Radio Protocol Hierarchy",
                    SectionType = "communication",
                    SortOrder = 1,
                    Content = @"### Standard Spaceflight Distress Declarations
Radio discipline under emergency pressure must be concise, unambiguous, and authoritative:
- **MAYDAY (Repeated 3 times):** Signifies an immediate, grave threat to crew life or spacecraft survival requiring evacuation or radical intervention.
- **PAN-PAN (Repeated 3 times):** Signifies an urgent situation concerning vehicle safety that does not require immediate abandon-ship action.
- **Flight Rules Priority:** Life Safety $\rightarrow$ Vehicle Survival $\rightarrow$ Mission Success."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "2. Safe Haven Sheltering vs Evacuation Decision Matrix",
                    SectionType = "decision_matrix",
                    SortOrder = 2,
                    Content = @"### The Flight Director Matrix
When an uncontained hazard (toxic spill, uncontrollable fire, or kinetic hull breach) threatens the station, two evacuation stages exist:
1. **Safe Haven Ingress:** Crew shelters in docked return vehicles (Soyuz or Crew Dragon) with vehicle hatches open. Vehicles provide autonomous oxygen and scrubbing while ground assesses recoverability.
2. **Station Abandonment (Emergency Undock):** Vehicle hatches closed, leak check verified, umbilical released, and emergency departure burn initiated."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "3. Emergency Undocking & Separation Checklist",
                    SectionType = "procedures",
                    SortOrder = 3,
                    Content = @"### Departure Sequence Under Time Criticality
1. **Muster & Accountability:** 100% headcount accounted for in designated return seats.
2. **Retrieve Essential Records:** Flight logs, flash drive telemetry cubes, and emergency medical kits stowed.
3. **Module Hatch Closure:** Progressively latch all interconnecting module hatches to preserve surviving compartments.
4. **Spacecraft Hatch Lock & Leak Check:** Verify pressure integrity across the vestibule ($5\text{ minute delta-P check}$).
5. **Separation Command:** Fire pyrotechnic or mechanical docking latch releases; fire separation RCS thrusters."
                }
            },
            QuizQuestions = new List<AssessmentQuestion>
            {
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 1,
                    QuestionText = "Under International Space Station flight rules, what is the fundamental priority hierarchy during all operational emergencies?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "Mission Objectives -> Vehicle Survival -> Crew Life Safety",
                        "Life Safety -> Vehicle Survival -> Mission Objectives",
                        "Science Experiments -> Spacecraft Integrity -> Crew Comfort",
                        "Communication with Public Media -> Life Safety -> Vehicle Survival"
                    }),
                    CorrectAnswer = 1,
                    Explanation = "The universal aerospace flight rule hierarchy strictly dictates Life Safety first, Vehicle Survival second, and Mission Objectives third.",
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 2,
                    QuestionText = "What is the difference between taking 'Safe Haven' in a docked return vehicle and executing an 'Emergency Undock'?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "They are identical terms with no difference",
                        "Safe Haven shelters crew inside the return vehicle with hatches ready while ground evaluates recoverability; Emergency Undock permanently severs connection and departs the station",
                        "Safe Haven involves spacewalking, while Emergency Undock stays inside",
                        "Safe Haven is only used for sleeping"
                    }),
                    CorrectAnswer = 1,
                    Explanation = "Safe Haven allows astronauts to preserve life support in an independent vehicle without sacrificing the space station until abandonment becomes mandatory.",
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 3,
                    QuestionText = "Why must astronauts progressively seal interconnecting hatches behind them as they move towards the emergency escape vehicle?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "To lock out intruders",
                        "To isolate compromised or depressurizing modules and preserve structural atmosphere in surviving station segments",
                        "To prevent air drafts from slowing down their movement",
                        "To comply with thermal radiator warranties"
                    }),
                    CorrectAnswer = 1,
                    Explanation = "Closing bulkhead hatches isolates breaches and protects uncompromised modules, potentially allowing future salvage or safe haven recovery.",
                }
            },
            PracticalExercises = new List<PracticalExercise>
            {
                new()
                {
                    PracticalExerciseId = exerciseId,
                    LessonId = lessonId,
                    ExerciseNumber = 7,
                    Title = "LAB 07 – Station Catastrophic Evacuation & Egress to Soyuz/Dragon",
                    Scenario = "Orbital debris damage forces full station evacuation. Broadcast MAYDAY, muster crew, stow critical telemetry payloads, seal transit hatches, and execute emergency undocking.",
                    LearningObjective = "Execute spacecraft abort protocols, coordinate crew muster, verify hatch seal integrity, and execute emergency separation checklists.",
                    InitialConditions = "{\"maydayDeclared\": false, \"crewMustered\": false, \"allHatchesSealed\": false}",
                    AvailableActions = "[\"DECLARE_MAYDAY\", \"MUSTER_CREW_DOCKING\", \"STOW_CRITICAL_PAYLOADS\", \"SEAL_ALL_HATCHES\", \"INGRESS_RETURN_VEHICLE\", \"RUN_LEAK_CHECK\", \"EXECUTE_UNDOCK\"]",
                    EvaluationCriteria = "{\"evacuationSuccessful\": true, \"requiredActions\": [\"DECLARE_MAYDAY\", \"MUSTER_CREW_DOCKING\", \"SEAL_ALL_HATCHES\", \"INGRESS_RETURN_VEHICLE\", \"EXECUTE_UNDOCK\"]}",
                    SortOrder = 7
                }
            }
        };
    }
}
