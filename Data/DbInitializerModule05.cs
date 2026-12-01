using System.Text.Json;
using AstroBase.API.Models;
using Microsoft.EntityFrameworkCore;

namespace AstroBase.API.Data;

public static class DbInitializerModule05
{
    public static readonly Guid Module05Id = Guid.Parse("50505050-5050-5050-5050-505050505050");

    public static async Task SeedModule05Async(ApplicationDbContext context, Guid courseId)
    {
        var existingModule = await context.TrainingModules
            .Include(m => m.Lessons)
                .ThenInclude(l => l.Sections)
            .Include(m => m.Lessons)
                .ThenInclude(l => l.QuizQuestions)
            .Include(m => m.Lessons)
                .ThenInclude(l => l.PracticalExercises)
            .FirstOrDefaultAsync(m => m.ModuleNumber == 5 && m.CourseId == courseId);

        if (existingModule == null)
        {
            var module05 = new TrainingModule
            {
                TrainingModuleId = Module05Id,
                CourseId = courseId,
                ModuleNumber = 5,
                Title = "PLANETARY SCIENCE & EXPLORATION",
                Description = "Learn the scientific fundamentals of the Moon and Mars, their environmental conditions, planetary geology, reduced gravity, and the techniques astronauts and robotic rovers use to explore extraterrestrial surfaces.",
                Difficulty = "Intermediate / Exploration Science",
                EstimatedDurationMinutes = 420,
                IsPublished = true,
                CreatedAt = DateTime.UtcNow,
                Lessons = CreateModule05Lessons()
            };

            context.TrainingModules.Add(module05);
            await context.SaveChangesAsync();
        }
        else
        {
            if (existingModule.Lessons.Count < 7)
            {
                var existingLessons = existingModule.Lessons.ToList();
                context.Lessons.RemoveRange(existingLessons);
                await context.SaveChangesAsync();

                var lessons = CreateModule05Lessons();
                foreach (var l in lessons)
                {
                    l.TrainingModuleId = existingModule.TrainingModuleId;
                    context.Lessons.Add(l);
                }
                await context.SaveChangesAsync();
            }
        }
    }

    private static List<Lesson> CreateModule05Lessons()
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
        var lessonId = Guid.Parse("50505050-5050-5050-5050-505050505001");
        var exerciseId = Guid.Parse("50505050-5050-5050-5050-505050505101");

        return new Lesson
        {
            LessonId = lessonId,
            TrainingModuleId = Module05Id,
            LessonNumber = 1,
            Title = "Moon and Mars Geology",
            Description = "Investigate the comparative planetary geology of the Moon and Mars: lunar impact maria, anorthositic highlands, Martian shield volcanoes, rift valleys, and paleolake basins.",
            Content = "Comprehensive comparative planetary geology, volcanism, cratering chronologies, and sedimentary aqueous deposition.",
            EstimatedDurationMinutes = 60,
            SortOrder = 1,
            IsPublished = true,
            Sections = new List<LessonSection>
            {
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "1. Introduction to Comparative Planetary Geology",
                    SectionType = "introduction",
                    SortOrder = 1,
                    Content = @"### Geological Evolution of Rocky Worlds
Planetary geology examines the origin, evolution, and physical processes shaping terrestrial bodies in our solar system. The Moon and Mars represent two fundamentally different evolutionary paths:
- **The Moon (Luna):** A geologically dead, airless world preserving a pristine record of the Late Heavy Bombardment (~3.9 billion years ago).
- **Mars (Ares):** A dynamic world characterized by past catastrophic volcanism, tectonic crustal rifting, catastrophic glacial floods, and ancient river networks."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "2. Lunar Geological Provinces: Maria vs Highlands",
                    SectionType = "lunar_geology",
                    SortOrder = 2,
                    Content = @"### Stratigraphy of the Moon
1. **Lunar Highlands (Terrae):** The ancient light-colored crust composed predominantly of **Anorthosite** (calcium-rich plagioclase feldspar) formed from a global magma ocean 4.4 billion years ago. Heavily cratered and rugged.
2. **Lunar Maria:** Dark, smooth basaltic lava plains filling huge impact basins (e.g., Mare Imbrium, Mare Tranquillitatis) between 3.8 and 3.1 billion years ago. Rich in iron and titanium ($FeTiO_3$ ilmenite).
3. **Regolith & Breccias:** Impact gardening over billions of years shattered bedrock into a fine-grained, glass-rich abrasive powder 4 to 15 meters thick."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "3. Martian Geology: Volcanoes, Canyons & Aqueous Sediments",
                    SectionType = "martian_geology",
                    SortOrder = 3,
                    Content = @"### Crustal Features of Mars
- **Olympus Mons:** The largest known shield volcano in the solar system, rising 21.9 km above datum with a basal diameter of 600 km—built by stationary hot-spot volcanism without plate tectonics.
- **Valles Marineris:** A massive tectonic crustal rift system spanning 4,000 km in length and up to 7 km deep (dwarfing Earth's Grand Canyon).
- **Aqueous Sedimentary Deltas (Jezero & Eberswalde):** Layered mudstones and cross-bedded deltaic sandstones proving persistent liquid water during the early Noachian epoch."
                }
            },
            QuizQuestions = new List<AssessmentQuestion>
            {
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 1,
                    QuestionText = "What primary rock type constitutes the ancient, light-colored lunar highlands?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "Basalt",
                        "Anorthosite (plagioclase feldspar)",
                        "Granite",
                        "Sandstone"
                    }),
                    CorrectAnswer = 1,
                    Explanation = "The lunar highlands are composed of anorthosite, an igneous rock that crystallized and floated to the top of the primordial lunar magma ocean ~4.4 billion years ago.",
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 2,
                    QuestionText = "Why was Olympus Mons on Mars able to grow to over 21 kilometers in height, far exceeding any volcano on Earth?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "Mars has higher gravity than Earth",
                        "Mars lacks moving plate tectonics, allowing stationary mantle plumes to erupt magma in the same spot for millions of years",
                        "Olympus Mons is made of solid ice",
                        "Meteorite impacts pushed the mountain upwards"
                    }),
                    CorrectAnswer = 1,
                    Explanation = "Because Mars has a stationary crust without active plate tectonics, hotspot magma eruptions repeatedly accumulate over a single volcanic caldera over hundreds of millions of years.",
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 3,
                    QuestionText = "What geological feature inside Jezero Crater provides the strongest evidence of past liquid water on Mars?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "Rhythmic cross-bedded fluvial delta sandstones and phyllosilicate clay deposits",
                        "Basaltic lava tubes",
                        "Impact ejecta rays",
                        "Active hydrothermal geysers"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "The fan-shaped river delta at Jezero Crater contains layered sedimentary deposits and clay minerals that only form in prolonged standing water.",
                }
            },
            PracticalExercises = new List<PracticalExercise>
            {
                new()
                {
                    PracticalExerciseId = exerciseId,
                    LessonId = lessonId,
                    ExerciseNumber = 1,
                    Title = "LAB 01 – Planetary Geology Explorer",
                    Scenario = "Inspect the high-resolution 3D Moon and Mars terrain models. Locate and classify major geological formations including Mare Tranquillitatis, Tycho crater, Olympus Mons, and the Jezero delta.",
                    LearningObjective = "Identify and classify planetary geological structures and compare lunar impact versus Martian volcanic and fluvial features.",
                    InitialConditions = "{\"targetBody\": \"Both\", \"inspectedFeatures\": []}",
                    AvailableActions = "[\"INSPECT_LUNAR_MARE\", \"INSPECT_HIGHLANDS\", \"INSPECT_SHIELD_VOLCANO\", \"INSPECT_DELTA_STRATA\"]",
                    EvaluationCriteria = "{\"minFeaturesIdentified\": 4, \"classificationAccuracy\": 100}",
                    SortOrder = 1
                }
            }
        };
    }

    private static Lesson CreateLesson02()
    {
        var lessonId = Guid.Parse("50505050-5050-5050-5050-505050505002");
        var exerciseId = Guid.Parse("50505050-5050-5050-5050-505050505102");

        return new Lesson
        {
            LessonId = lessonId,
            TrainingModuleId = Module05Id,
            LessonNumber = 2,
            Title = "Gravity and Atmospheric Differences",
            Description = "Quantify surface gravity variations ($1g$ vs $0.38g$ vs $0.16g$), atmospheric pressure gradients, aerodynamic drag, and physiological adaptations required for human mobility.",
            Content = "Newtonian surface gravity, atmospheric barometric equations, micro-atmospheres, and astronaut locomotion biomechanics.",
            EstimatedDurationMinutes = 60,
            SortOrder = 2,
            IsPublished = true,
            Sections = new List<LessonSection>
            {
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "1. Surface Gravity Comparison & Kinematics",
                    SectionType = "gravity_physics",
                    SortOrder = 1,
                    Content = @"### Gravity Across the Inner Solar System
Surface gravity is dictated by Newton's law of universal gravitation ($g = G \frac{M}{R^2}$):
- **Earth ($1.0g$):** $9.81\text{ m/s}^2$. Standard evolutionary baseline for human bones, cardiovascular balance, and muscles.
- **Mars ($0.38g$):** $3.72\text{ m/s}^2$. A 90 kg astronaut weighs only 34.2 kg equivalent. Reduced gravity enables carrying heavier life-support packs but requires modified gait mechanics.
- **The Moon ($0.165g$):** $1.62\text{ m/s}^2$. Approximately one-sixth Earth gravity. Astronauts develop a distinctive **loping kangaroo hop** to maintain forward traction without slip."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "2. Atmospheric Boundaries: Vacuum vs Carbon Dioxide",
                    SectionType = "atmosphere_science",
                    SortOrder = 2,
                    Content = @"### Atmospheric Pressure Comparison
| Parameter | Earth | Mars | The Moon |
|---|---|---|---|
| **Surface Pressure** | $101.3\text{ kPa}$ ($1\text{ atm}$) | $0.636\text{ kPa}$ ($6.1\text{ mbar}$) | $<10^{-9}\text{ Pa}$ (Hard vacuum) |
| **Dominant Gas** | $N_2$ ($78\%$), $O_2$ ($21\%$) | $CO_2$ ($95.3\%$) | Trace noble gases |
| **Armstrong Limit** | $19.2\text{ km}$ altitude | At surface level | At surface level |
| **Parachute Landing** | Standard recovery | Requires supersonic retro-propulsion | Impossible (no drag) |

> [!NOTE]
> The **Armstrong Limit** is the atmospheric pressure ($6.3\text{ kPa}$) at which water boils at normal human body temperature ($37^\circ\text{C}$). Mars' surface pressure ($0.6\text{ kPa}$) is far below this limit; unprotected human blood and bodily fluids would immediately boil into vapor."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "3. Spacesuit & Habitat Pressure Architecture",
                    SectionType = "spacesuit_architecture",
                    SortOrder = 3,
                    Content = @"### Why Pressure Suits are Essential
Because neither the Moon nor Mars provides breathable oxygen or sufficient barometric pressure:
1. Spacesuits must provide continuous positive internal pressure ($25\text{ to } 35\text{ kPa}$ pure $O_2$).
2. Habitat airlocks require sequential depressurization before surface egress.
3. Rovers must either be unpressurized (requiring spacesuits) or pressurized (shirt-sleeve operations with suit ports)."
                }
            },
            QuizQuestions = new List<AssessmentQuestion>
            {
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 1,
                    QuestionText = "If an astronaut equipped with an exploration backpack has a total mass of 120 kg, what is their weight on the surface of Mars ($g = 3.72\\text{ m/s}^2$)?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "1,177 N",
                        "446 N",
                        "194 N",
                        "60 N"
                    }),
                    CorrectAnswer = 1,
                    Explanation = "Weight = Mass × Gravity = 120 kg × 3.72 m/s² = 446.4 Newtons (compared to 1,177 N on Earth).",
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 2,
                    QuestionText = "What is the primary constituent of the thin Martian atmosphere?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "Carbon Dioxide (CO2 - 95%)",
                        "Nitrogen (N2 - 78%)",
                        "Methane (CH4 - 90%)",
                        "Pure Oxygen (O2)"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "The atmosphere of Mars is 95.3% Carbon Dioxide, with minor fractions of Nitrogen (2.6%) and Argon (1.9%).",
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 3,
                    QuestionText = "Why cannot standard parachutes alone safely land heavy human payloads onto the surface of Mars?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "Mars has too much magnetic interference",
                        "The Martian surface atmospheric density is less than 1% of Earth's, providing insufficient aerodynamic drag to arrest terminal descent velocity",
                        "Parachutes dissolve in carbon dioxide",
                        "Martian gravity is too high for parachutes"
                    }),
                    CorrectAnswer = 1,
                    Explanation = "With an atmospheric density <1% of Earth's, parachutes only slow spacecraft to subsonic speeds (~60-100 m/s); terminal touchdown requires supersonic retro-propulsion or sky-crane rocket engines.",
                }
            },
            PracticalExercises = new List<PracticalExercise>
            {
                new()
                {
                    PracticalExerciseId = exerciseId,
                    LessonId = lessonId,
                    ExerciseNumber = 2,
                    Title = "LAB 02 – Gravity and Environment Simulator",
                    Scenario = "Adjust the planetary gravity and atmospheric slider between Earth, Moon, and Mars. Observe simulated astronaut jump heights, pendulum periods, and ballistic projectile arcs.",
                    LearningObjective = "Calculate kinematic differences in locomotion, jump height, and terminal velocities across reduced-gravity planetary environments.",
                    InitialConditions = "{\"selectedBody\": \"Earth\", \"gravityMps2\": 9.81}",
                    AvailableActions = "[\"SET_BODY_EARTH\", \"SET_BODY_MOON\", \"SET_BODY_MARS\", \"TRIGGER_JUMP_EXPERIMENT\"]",
                    EvaluationCriteria = "{\"gravityCalculationsCompleted\": true, \"accuracyScore\": 100}",
                    SortOrder = 2
                }
            }
        };
    }

    private static Lesson CreateLesson03()
    {
        var lessonId = Guid.Parse("50505050-5050-5050-5050-505050505003");
        var exerciseId = Guid.Parse("50505050-5050-5050-5050-505050505103");

        return new Lesson
        {
            LessonId = lessonId,
            TrainingModuleId = Module05Id,
            LessonNumber = 3,
            Title = "Radiation and Environmental Hazards",
            Description = "Analyze the primary threats to surface missions: Galactic Cosmic Rays, Solar Particle Events, toxic abrasive regolith dust, extreme diurnal thermal swings, and surface meteorite hazards.",
            Content = "Ionizing radiation environments, space weathering, perchlorate toxicity, electrostatic dust levitation, and habitat radiation mitigation.",
            EstimatedDurationMinutes = 60,
            SortOrder = 3,
            IsPublished = true,
            Sections = new List<LessonSection>
            {
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "1. Ionizing Radiation on Unprotected Planetary Surfaces",
                    SectionType = "radiation_hazards",
                    SortOrder = 1,
                    Content = @"### Surface Radiation Environments
Unlike Earth, neither the Moon nor Mars possesses a global dipolar magnetosphere to deflect charged particles.
- **Lunar Surface:** Completely unshielded from Galactic Cosmic Rays (GCRs) and episodic Solar Particle Events (SPEs). Annual dose exceeds $380\text{ mSv/year}$.
- **Martian Surface:** The thin $CO_2$ column provides a modest $20\text{ g/cm}^2$ of atmospheric mass shielding, reducing surface doses to approximately $240\text{ to } 300\text{ mSv/year}$ (still over 100 times Earth background)."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "2. Lunar and Martian Dust: Abrasive and Chemical Hazards",
                    SectionType = "dust_hazards",
                    SortOrder = 2,
                    Content = @"### The Menace of Planetary Dust
1. **Lunar Regolith Shards:** Without wind or water erosion, lunar dust particles are sharp, jagged micro-glass shards created by micrometeorite vapor condensation. They abrade suit fabrics, degrade pressure seals, and cause acute **lunar hay fever** pulmonary inflammation.
2. **Martian Toxic Perchlorates:** Martian regolith contains $0.5\text{ to } 1.0\%$ toxic magnesium and calcium perchlorates ($ClO_4^-$). Perchlorates disrupt human thyroid function and require strict decontamination suit-lock protocols to prevent habitat air ingress."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "3. In-Situ Shielding: Regolith Berms & Lava Tubes",
                    SectionType = "shielding_strategy",
                    SortOrder = 3,
                    Content = @"### Engineering Habitat Protection
- **Regolith Burial:** Placing a 2 to 3 meter layer of unrefined regolith over inflatable habitat modules blocks 95% of cosmic radiation and micrometeorites while providing thermal insulation.
- **Subsurface Lava Tubes:** Collapsed skylights on both the Moon (Marius Hills) and Mars (Tharsis) lead into massive underground basaltic lava tubes up to 500 meters wide, offering natural radiation shelters."
                }
            },
            QuizQuestions = new List<AssessmentQuestion>
            {
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 1,
                    QuestionText = "Why is lunar regolith dust far more abrasive and dangerous to spacesuit joints than terrestrial desert sand?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "Lunar dust is radioactive",
                        "Without atmospheric wind or water erosion, lunar particles are sharp, jagged glass shards with electrostatic charge",
                        "Lunar dust is made of diamond crystal",
                        "Lunar dust melts spacesuit rubber"
                    }),
                    CorrectAnswer = 1,
                    Explanation = "In the vacuum of space, micrometeorite impacts shatter rock into jagged, razor-sharp glassy fragments that are never weathered smooth by wind or water.",
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 2,
                    QuestionText = "What toxic chemical compound present in Martian soil poses a severe medical hazard to human thyroid function if tracked inside habitats?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "Sodium Chloride",
                        "Perchlorates (ClO4-)",
                        "Calcium Carbonate",
                        "Silicon Dioxide"
                    }),
                    CorrectAnswer = 1,
                    Explanation = "Perchlorates found in Martian soil (identified by Phoenix and Curiosity) are powerful oxidizers that inhibit iodine uptake by the human thyroid gland.",
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 3,
                    QuestionText = "What thickness of lunar or Martian regolith mass covering a habitat provides effective protection against cosmic radiation and micrometeorites?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "1 to 2 millimeters",
                        "2 to 3 meters",
                        "50 meters",
                        "1 kilometer"
                    }),
                    CorrectAnswer = 1,
                    Explanation = "A regolith berm or overburden of 2 to 3 meters provides approximately 400-500 g/cm² of mass shielding, reducing ionizing radiation to near-Earth baseline levels.",
                }
            },
            PracticalExercises = new List<PracticalExercise>
            {
                new()
                {
                    PracticalExerciseId = exerciseId,
                    LessonId = lessonId,
                    ExerciseNumber = 3,
                    Title = "LAB 03 – Planetary Hazard Assessment",
                    Scenario = "Analyze telemetry from an exposed surface site vs a regolith-shielded habitat vs a subterranean lava tube. Quantify radiation dose rates, dust exposure risks, and thermal fluctuations.",
                    LearningObjective = "Evaluate planetary environmental risks (GCRs, SPEs, perchlorates, extreme temperatures) and recommend habitat shielding configurations.",
                    InitialConditions = "{\"siteLocation\": \"Mars Surface Unshielded\", \"radiationDoseRate\": 240000}",
                    AvailableActions = "[\"ANALYZE_EXPOSED_SURFACE\", \"DEPLOY_REGOLITH_BERM\", \"INSPECT_LAVA_TUBE\", \"VERIFY_DUST_BARRIER\"]",
                    EvaluationCriteria = "{\"hazardsMitigated\": true, \"protectionScore\": 95}",
                    SortOrder = 3
                }
            }
        };
    }

    private static Lesson CreateLesson04()
    {
        var lessonId = Guid.Parse("50505050-5050-5050-5050-505050505004");
        var exerciseId = Guid.Parse("50505050-5050-5050-5050-505050505104");

        return new Lesson
        {
            LessonId = lessonId,
            TrainingModuleId = Module05Id,
            LessonNumber = 4,
            Title = "Surface Exploration Techniques",
            Description = "Master the operational doctrines of planetary surface field science: geological mapping, remote sensing, traverse planning, slope limits, and tactical voice communications with ground control.",
            Content = "Traverse execution, terrain slope safety, field geology protocol, remote sensing instruments, and mission control coordination.",
            EstimatedDurationMinutes = 60,
            SortOrder = 4,
            IsPublished = true,
            Sections = new List<LessonSection>
            {
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "1. Field Reconnaissance & Geological Mapping",
                    SectionType = "field_recon",
                    SortOrder = 1,
                    Content = @"### Systematic Planetary Surface Survey
Surface field exploration follows a disciplined investigative progression:
1. **Orbital Context:** High-resolution orbital imagery (e.g., HiRISE at $25\text{ cm/pixel}$) defines regional boundaries and targets.
2. **Visual Reconnaissance:** Identifying contact zones between distinct geological formations (unconformities, ejecta blankets, bedrock scarps).
3. **In-Situ Stratigraphic Logging:** Recording layer strike, dip, bed thickness, grain size, and sedimentary structures."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "2. Traverse Planning & Slope Safety Limits",
                    SectionType = "traverse_planning",
                    SortOrder = 2,
                    Content = @"### Traverse Safety Rules
Operating vehicles and suited crew on extraterrestrial slopes involves strict limits:
- **Maximum Safe Slope Gradient:** Sustained travel on slopes $>15^\circ$ is prohibited to prevent rover wheel spin-out or roll-over.
- **Angle of Repose:** Loose planetary regolith begins sliding at approximately $30^\circ \text{ to } 34^\circ$.
- **Walk-Back Constraint:** An astronaut traverse team must always preserve sufficient consumable reserves (oxygen, battery, cooling water) to walk back to the habitat on foot if the rover suffers catastrophic mobility failure."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "3. Scientific Remote Sensing Payloads",
                    SectionType = "instruments",
                    SortOrder = 3,
                    Content = @"### Portable Exploration Instruments
- **Laser-Induced Breakdown Spectroscopy (LIBS):** Fires focused laser pulses to ablate surface dust and analyze plasma light emissions for elemental composition.
- **Ground-Penetrating Radar (GPR):** Emits electromagnetic pulses to map subsurface stratigraphy and detect buried ice layers down to 10+ meters.
- **Multispectral Panoramic Cameras:** Captures narrow-band visible and near-infrared reflectance to diagnose mineralogy (hematite, jarosite, olivine)."
                }
            },
            QuizQuestions = new List<AssessmentQuestion>
            {
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 1,
                    QuestionText = "Under standard planetary exploration flight rules, what is the 'Walk-Back Constraint'?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "Astronauts must walk backwards when climbing craters",
                        "Astronauts cannot travel farther from the habitat or lander than their remaining spacesuit consumables would allow them to walk back on foot if their rover fails",
                        "Rovers must drive back autonomously without crew",
                        "Astronauts must return to Earth after every EVA"
                    }),
                    CorrectAnswer = 1,
                    Explanation = "The walk-back limit ensures that in the event of total rover immobilization, astronauts have enough suit oxygen, power, and water to walk back to safety without assistance.",
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 2,
                    QuestionText = "What slope angle is generally considered the maximum safe limit for sustained rover operations on loose regolith?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "Up to 60 degrees",
                        "12 to 15 degrees",
                        "Less than 1 degree",
                        "Slopes do not affect rovers"
                    }),
                    CorrectAnswer = 1,
                    Explanation = "Slopes steeper than 15 degrees risk catastrophic wheel slippage, trenching, or roll-over on loose extraterrestrial soils.",
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 3,
                    QuestionText = "How does Ground-Penetrating Radar (GPR) assist astronauts and rovers in planetary exploration?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "It measures air temperature",
                        "It transmits radio pulses into the ground to detect subsurface rock layers, buried ice, and hollow lava tubes",
                        "It communicates with satellites",
                        "It vaporizes boulders in the path"
                    }),
                    CorrectAnswer = 1,
                    Explanation = "GPR (like RIMFAX on the Perseverance rover) emits radio waves into the planetary crust to map subsurface dielectric variations and identify buried geologic features.",
                }
            },
            PracticalExercises = new List<PracticalExercise>
            {
                new()
                {
                    PracticalExerciseId = exerciseId,
                    LessonId = lessonId,
                    ExerciseNumber = 4,
                    Title = "LAB 04 – Surface Exploration Mission",
                    Scenario = "Plan and execute a safe surface exploration traverse route across a boulder-strewn Martian plain to inspect an ancient delta outcrop. Avoid steep slopes (>15 deg) and record geological observations.",
                    LearningObjective = "Chart safe exploration routes, respect the walk-back constraint, and identify high-value geological contact boundaries.",
                    InitialConditions = "{\"routePlanned\": false, \"walkBackMarginPercent\": 100}",
                    AvailableActions = "[\"PLOT_WAYPOINT_ALPHA\", \"CHECK_SLOPE_ANGLES\", \"VERIFY_WALKBACK_MARGIN\", \"LOG_GEOLOGICAL_STRATA\"]",
                    EvaluationCriteria = "{\"maxSlopeExceeded\": false, \"geologicalTargetsMapped\": 3}",
                    SortOrder = 4
                }
            }
        };
    }

    private static Lesson CreateLesson05()
    {
        var lessonId = Guid.Parse("50505050-5050-5050-5050-505050505005");
        var exerciseId = Guid.Parse("50505050-5050-5050-5050-505050505105");

        return new Lesson
        {
            LessonId = lessonId,
            TrainingModuleId = Module05Id,
            LessonNumber = 5,
            Title = "Rover Operation Fundamentals",
            Description = "Operate planetary rovers: rocker-bogie mobility kinematics, autonomous obstacle hazard avoidance, power budgets (RTG vs Solar), and command execution under significant time-delay latency.",
            Content = "Rocker-bogie chassis design, wheel drive motors, radio communication latency, energy management, and autonomous pathfinding.",
            EstimatedDurationMinutes = 60,
            SortOrder = 5,
            IsPublished = true,
            Sections = new List<LessonSection>
            {
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "1. Rocker-Bogie Suspension Mechanics",
                    SectionType = "rover_engineering",
                    SortOrder = 1,
                    Content = @"### Overcoming Rugged Obstacles Without Springs
Planetary rovers (Curiosity, Perseverance) employ a **rocker-bogie** suspension system without springs:
- **Kinematic Differential:** A central differential pivot averages the pitch of both sides, keeping all six wheels in contact with uneven ground.
- **Obstacle Clearance:** Enables the rover to climb over rocks and obstacles larger than the diameter of its wheels ($>50\text{ cm}$) without tipping over.
- **Independent In-Wheel Actuators:** Each wheel has its own brushless DC motor and steering actuators on the four corner wheels."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "2. Communication Delay & Autonomous Driving",
                    SectionType = "latency_autonav",
                    SortOrder = 2,
                    Content = @"### Why Joysticking a Mars Rover is Impossible
- **Speed of Light Delay:** Radio signals between Earth and Mars take 3 to 22 minutes each way ($6\text{ to } 44\text{ minutes round-trip}$).
- **Autonomous Navigation (AutoNav):** Roers capture stereo images with front hazard cameras, generate 3D digital elevation models (DEMs), evaluate geometric hazards (slopes, step-hazards, wheel traps), and select their own path in real time."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "3. Power Architecture: Solar Panels vs MMRTG",
                    SectionType = "power_systems",
                    SortOrder = 3,
                    Content = @"### Energy Sources on Alien Worlds
- **Solar Photovoltaics:** Subject to dust deposition (which ended the Opportunity and InSight missions) and seasonal winter insolation drops.
- **Multi-Mission Radioisotope Thermoelectric Generator (MMRTG):** Converts heat from the decay of Plutonium-238 ($4.8\text{ kg}$) into ~110 Watts of constant electrical power day and night, unaffected by dust storms."
                }
            },
            QuizQuestions = new List<AssessmentQuestion>
            {
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 1,
                    QuestionText = "Why cannot flight operators on Earth drive a Mars rover in real-time using a traditional joystick?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "Mars rovers do not have steering wheels",
                        "The speed of light produces a 3 to 22 minute one-way radio communication latency between Earth and Mars",
                        "Martian dust blocks all radio signals",
                        "NASA satellites only orbit Mars once a year"
                    }),
                    CorrectAnswer = 1,
                    Explanation = "Due to the vast distance between Earth and Mars (55 to 400 million kilometers), radio signals take minutes to travel, making real-time interactive driving impossible without onboard autonomy.",
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 2,
                    QuestionText = "What mechanical suspension architecture allows planetary rovers to traverse boulders larger than their wheels while keeping all wheels on the ground?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "Coil spring shock absorbers",
                        "Rocker-Bogie suspension with a central differential pivot",
                        "Rigid four-wheel axle",
                        "Caterpillar tank tracks"
                    }),
                    CorrectAnswer = 1,
                    Explanation = "The rocker-bogie mechanism uses articulated links and a differential pivot to equalize wheel loading across extreme topography without springs.",
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 3,
                    QuestionText = "What is the primary operational advantage of an MMRTG nuclear power source compared to solar panels for long-duration planetary rovers?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "It is cheaper to manufacture",
                        "It produces constant electrical power and waste heat continuously regardless of night, dust storms, or season",
                        "It makes the rover drive faster than the speed of sound",
                        "It absorbs carbon dioxide from the air"
                    }),
                    CorrectAnswer = 1,
                    Explanation = "MMRTGs convert plutonium decay heat into electricity reliably for decades, unaffected by dust deposition on solar panels or long polar nights.",
                }
            },
            PracticalExercises = new List<PracticalExercise>
            {
                new()
                {
                    PracticalExerciseId = exerciseId,
                    LessonId = lessonId,
                    ExerciseNumber = 5,
                    Title = "LAB 05 – Rover Driving Challenge",
                    Scenario = "Command a 3D planetary rover across a rocky obstacle course under simulated communication delay. Maneuver around boulders, maintain battery reserve, and reach the designated science target.",
                    LearningObjective = "Execute rover waypoint driving commands, account for signal latency, avoid terrain hazards, and optimize battery consumption.",
                    InitialConditions = "{\"batteryPercent\": 100.0, \"distanceMeters\": 0.0, \"targetReached\": false}",
                    AvailableActions = "[\"COMMAND_DRIVE_FORWARD\", \"COMMAND_STEER_HEADING\", \"EXECUTE_HAZARD_SCAN\", \"RECHARGE_BATTERY\"]",
                    EvaluationCriteria = "{\"targetReached\": true, \"minBatteryRemaining\": 50.0}",
                    SortOrder = 5
                }
            }
        };
    }

    private static Lesson CreateLesson06()
    {
        var lessonId = Guid.Parse("50505050-5050-5050-5050-505050505006");
        var exerciseId = Guid.Parse("50505050-5050-5050-5050-505050505106");

        return new Lesson
        {
            LessonId = lessonId,
            TrainingModuleId = Module05Id,
            LessonNumber = 6,
            Title = "Scientific Sample Collection",
            Description = "Execute pristine planetary sample acquisition: target rock triage, percussive core drilling, surface scooping, hermetic tube sealing, and rigorous forward/backward planetary protection.",
            Content = "Astrobiological sampling, rotary percussive coring, sample tube sealing, cleanroom caching, and planetary protection doctrines.",
            EstimatedDurationMinutes = 60,
            SortOrder = 6,
            IsPublished = true,
            Sections = new List<LessonSection>
            {
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "1. Scientific Criteria for Sample Target Selection",
                    SectionType = "sample_triage",
                    SortOrder = 1,
                    Content = @"### Identifying High-Value Geologic Targets
Planetary sample collection requires meticulous screening to maximize scientific return:
- **Fine-Grained Sedimentary Rocks (Mudstones):** Highest priority for astrobiology because slow-settling lacustrine clays preserve organic carbon and cellular fossil micro-structures.
- **Igneous Bedrock (Basalt/Olivine):** Crucial for radiometric geochronology (crystallization age dating of planetary surfaces).
- **Secondary Carbonates and Sulfates:** Record ancient fluid pH, temperature, and geochemical habitability."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "2. Percussive Coring & Sample Tube Sealing",
                    SectionType = "coring_technology",
                    SortOrder = 2,
                    Content = @"### Rotary Percussive Sampling System
The rover robotic arm turret features a hollow diamond-impregnated coring bit:
1. **Abrasion Tool:** Scrapes away the weathered outer rind and dust coat ($~50\text{ mm}$ diameter, $~8\text{ mm}$ deep).
2. **Core Extraction:** The drill hammers and rotates, driving an ultra-clean titanium-nitride sample tube into bedrock to produce a solid rock cylinder ($13\text{ mm}$ diameter, $~60\text{ mm}$ length).
3. **Hermetic Gas-Tight Seal:** A motorized ram drives a mechanical expander plug into the tube collar to hermetically trap rock and volatile headspace gases."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "3. Planetary Protection Protocols",
                    SectionType = "planetary_protection",
                    SortOrder = 3,
                    Content = @"### Preventing Biological Contamination
- **Forward Contamination:** Bringing terrestrial microbes to Mars and falsely identifying them as alien life. Sample tubes are heat-baked at $>350^\circ\text{C}$ to achieve ultra-purity ($<1\text{ organic molecule/billion}$).
- **Backward Contamination:** Returning alien biohazards to Earth's biosphere. Sealed canisters require secondary biocontainment barriers."
                }
            },
            QuizQuestions = new List<AssessmentQuestion>
            {
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 1,
                    QuestionText = "Why are fine-grained sedimentary mudstones considered the highest priority target for astrobiological sample collection on Mars?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "They are the easiest to drill",
                        "They formed in tranquil standing water and possess the greatest capability to preserve microscopic fossils and organic biosignatures",
                        "They are magnetic",
                        "They contain pure rocket fuel"
                    }),
                    CorrectAnswer = 1,
                    Explanation = "Clay-rich mudstones deposited in ancient lakebeds preserve organic molecules and microfossils by excluding oxygen and sealing them in mineral lattices.",
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 2,
                    QuestionText = "What is 'Forward Contamination' in planetary exploration doctrine?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "A rover crashing into a rock",
                        "The inadvertent introduction of viable Earth microbes or organic chemicals onto another celestial body",
                        "Radioactive decay of spacecraft components",
                        "Astronauts getting lost on a traverse"
                    }),
                    CorrectAnswer = 1,
                    Explanation = "Forward contamination involves introducing terrestrial microorganisms to other worlds, which would corrupt scientific search for alien life and violate COSPAR guidelines.",
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 3,
                    QuestionText = "Why must planetary sample tubes be hermetically sealed immediately after drilling?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "To prevent the sample rock from floating away",
                        "To preserve volatile headspace gases and prevent atmospheric or terrestrial contamination",
                        "To make the tube lighter",
                        "To activate the laser sensor"
                    }),
                    CorrectAnswer = 1,
                    Explanation = "Hermetic sealing preserves trapped atmospheric gases, prevents exposure to ambient moisture or perchlorates, and locks in potential organic compounds.",
                }
            },
            PracticalExercises = new List<PracticalExercise>
            {
                new()
                {
                    PracticalExerciseId = exerciseId,
                    LessonId = lessonId,
                    ExerciseNumber = 6,
                    Title = "LAB 06 – Scientific Sample Collection Mission",
                    Scenario = "Position the rover robotic arm over an abraded rock target in Jezero Crater. Select the percussive core drill, extract a 60mm rock core, verify contamination protocols, and seal the sample tube.",
                    LearningObjective = "Execute the complete robotic arm sampling sequence, verify zero contamination, and hermetically seal planetary core samples.",
                    InitialConditions = "{\"targetIdentified\": true, \"tubeSealed\": false, \"contaminationRisk\": \"ZERO\"}",
                    AvailableActions = "[\"ABRADE_SURFACE_DUST\", \"DEPLOY_PERCUSSIVE_DRILL\", \"EXTRACT_ROCK_CORE\", \"SEAL_HERMETIC_TUBE\"]",
                    EvaluationCriteria = "{\"sampleCollected\": true, \"contaminationVerified\": true}",
                    SortOrder = 6
                }
            }
        };
    }

    private static Lesson CreateLesson07()
    {
        var lessonId = Guid.Parse("50505050-5050-5050-5050-505050505007");
        var exerciseId = Guid.Parse("50505050-5050-5050-5050-505050505107");

        return new Lesson
        {
            LessonId = lessonId,
            TrainingModuleId = Module05Id,
            LessonNumber = 7,
            Title = "Landing-Site Selection",
            Description = "Evaluate complex trade-offs in landing site selection: topographic slope thresholds, crater and boulder hazards, solar illumination, direct Earth communication, and scientific return.",
            Content = "Terrain safety criteria, slope gradient constraints, landing ellipses, solar illumination angles, and science vs safety trade-off matrices.",
            EstimatedDurationMinutes = 60,
            SortOrder = 7,
            IsPublished = true,
            Sections = new List<LessonSection>
            {
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "1. The Science vs Safety Decision Matrix",
                    SectionType = "decision_matrix",
                    SortOrder = 1,
                    Content = @"### Balancing Discovery Against Vehicle Survival
Selecting where to land a multi-billion dollar mission is one of the most critical decisions in aerospace engineering:
- **Scientific Ambition:** Geologists desire rugged, fractured canyons, impact crater walls, and chaotic boulder fields where ancient deep strata are exposed.
- **Engineering Reality:** Flight dynamics engineers desire flat, featureless, rock-free plains with $<5^\circ$ slopes to guarantee landing gear stability.
- **The Solution:** Advanced Terrain Relative Navigation (TRN) enables landing near high-value targets while autonomously diverting away from localized hazards during terminal descent."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "2. Critical Engineering Constraints",
                    SectionType = "engineering_limits",
                    SortOrder = 2,
                    Content = @"### Thresholds for Safe Surface Touchdown
1. **Slope Angle ($<10^\circ$ Safe, $>15^\circ$ Abort):** Excessive slopes cause touchdown tip-overs and prevent rover ingress/egress.
2. **Rock & Boulder Abundance ($<7\%$ Area):** Rocks taller than landing gear belly clearance ($>40\text{ cm}$) puncture tanks or damage heat shields.
3. **Atmospheric Elevation (Mars Only, $<-2.5\text{ km}$ Datum):** Lower terrain provides a thicker air column for atmospheric deceleration."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "3. Polar Environmental Criteria (The Artemis Paradigm)",
                    SectionType = "polar_criteria",
                    SortOrder = 3,
                    Content = @"### Lunar South Pole Site Selection
At the lunar poles ($>85^\circ\text{ S}$), the Sun barely grazes the horizon ($1.5^\circ$ above or below):
- **Peaks of Eternal Light:** Elevated crater rims (Shackleton, Malapert) receive $>90\%$ annual illumination for solar power.
- **Direct Line-of-Sight:** Continuous Earth visibility eliminates communication blackouts.
- **Proximity to PSRs:** Direct access into permanently shadowed crater floors hosting water ice deposits."
                }
            },
            QuizQuestions = new List<AssessmentQuestion>
            {
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 1,
                    QuestionText = "Why is low elevation (below -2.5 km Martian datum) a major advantage when choosing a landing site on Mars?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "It is closer to Earth",
                        "The thicker atmospheric column provides more aerodynamic drag and deceleration time before parachute and thruster touchdown",
                        "It is warmer than high elevations",
                        "The gravity is much stronger"
                    }),
                    CorrectAnswer = 1,
                    Explanation = "Landing in deep depressions or crater basins provides a taller column of atmosphere, giving entry spacecraft more air to bleed off kinetic velocity before deploying retro-rockets.",
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 2,
                    QuestionText = "Why are elevated crater rims near the Lunar South Pole (such as Shackleton Rim) prime candidate landing sites for the NASA Artemis base camp?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "They have dense alien vegetation",
                        "They combine near-continuous solar illumination (>90% of the year) with direct line-of-sight to Earth and proximity to shadow-trapped water ice",
                        "They are made of pure titanium metal",
                        "Gravity is double at the lunar poles"
                    }),
                    CorrectAnswer = 1,
                    Explanation = "Crater rims at the lunar poles experience continuous sunlight ('Peaks of Eternal Light') for uninterrupted solar energy, while sitting adjacent to dark ice-rich craters.",
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 3,
                    QuestionText = "What technology enabled Mars 2020 (Perseverance) to safely touch down in the treacherous terrain of Jezero Crater by comparing real-time descent camera images to an orbital hazard map?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "Terrain-Relative Navigation (TRN)",
                        "GPS satellite constellation",
                        "Human remote joystick control from Houston",
                        "Magnetic compass guidance"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "Terrain-Relative Navigation (TRN) takes optical images during parachute descent, matches landmarks against a hazard map onboard in real time, and steers the lander to a safe landing zone.",
                }
            },
            PracticalExercises = new List<PracticalExercise>
            {
                new()
                {
                    PracticalExerciseId = exerciseId,
                    LessonId = lessonId,
                    ExerciseNumber = 7,
                    Title = "LAB 07 – Landing-Site Selection Challenge",
                    Scenario = "Evaluate candidate landing sites across the Moon and Mars using scientific value, terrain slopes, boulder density, and communication conditions. Defend your optimal site selection before the Flight Director.",
                    LearningObjective = "Weigh scientific return against operational landing risk, evaluate topographic data, and select certified planetary landing zones.",
                    InitialConditions = "{\"selectedSite\": null, \"evaluationApproved\": false}",
                    AvailableActions = "[\"EVALUATE_JEZERO_DELTA\", \"EVALUATE_SHACKLETON_RIM\", \"EVALUATE_VALLES_MARINERIS\", \"SUBMIT_LANDING_APPROVAL\"]",
                    EvaluationCriteria = "{\"optimalSiteSelected\": true, \"rationaleScore\": 90}",
                    SortOrder = 7
                }
            }
        };
    }
}
