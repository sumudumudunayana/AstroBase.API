using System.Text.Json;
using AstroBase.API.Models;
using Microsoft.EntityFrameworkCore;

namespace AstroBase.API.Data;

public static class DbInitializerModule07
{
    public static readonly Guid Module07Id = Guid.Parse("70707070-7070-7070-7070-707070707070");

    public static async Task SeedModule07Async(ApplicationDbContext context, Guid courseId)
    {
        var existingModule = await context.TrainingModules
            .Include(m => m.Lessons)
                .ThenInclude(l => l.Sections)
            .Include(m => m.Lessons)
                .ThenInclude(l => l.QuizQuestions)
            .Include(m => m.Lessons)
                .ThenInclude(l => l.PracticalExercises)
            .FirstOrDefaultAsync(m => m.ModuleNumber == 7 && m.CourseId == courseId);

        if (existingModule == null)
        {
            var module07 = new TrainingModule
            {
                TrainingModuleId = Module07Id,
                CourseId = courseId,
                ModuleNumber = 7,
                Title = "SPACE SCIENCE & RESEARCH",
                Description = "Teach students how scientific research is conducted in space, how microgravity affects fluid, physical, and biological systems, and how astronauts collect, analyze, interpret, and communicate scientific evidence.",
                Difficulty = "Intermediate / Advanced Research",
                EstimatedDurationMinutes = 360,
                IsPublished = true,
                CreatedAt = DateTime.UtcNow,
                Lessons = CreateModule07Lessons()
            };

            context.TrainingModules.Add(module07);
            await context.SaveChangesAsync();
        }
        else
        {
            if (existingModule.Lessons.Count < 6)
            {
                var existingLessons = existingModule.Lessons.ToList();
                context.Lessons.RemoveRange(existingLessons);
                await context.SaveChangesAsync();

                var lessons = CreateModule07Lessons();
                foreach (var l in lessons)
                {
                    l.TrainingModuleId = existingModule.TrainingModuleId;
                    context.Lessons.Add(l);
                }
                await context.SaveChangesAsync();
            }
        }
    }

    private static List<Lesson> CreateModule07Lessons()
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
        var lessonId = Guid.Parse("70707070-7070-7070-7070-707070707001");
        return new Lesson
        {
            LessonId = lessonId,
            TrainingModuleId = Module07Id,
            LessonNumber = 1,
            Title = "Scientific Experimentation in Space",
            Description = "Principles of spaceflight scientific experimentation, formulating testable hypotheses, variable controls, payload equipment racks, and experimental repeatability.",
            Content = "Learn how scientists design and execute research aboard microgravity platforms such as the International Space Station, Columbus Laboratory, and sounding rockets.",
            EstimatedDurationMinutes = 60,
            SortOrder = 1,
            IsPublished = true,
            Sections = new List<LessonSection>
            {
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "1. Why Conduct Science Beyond Earth?",
                    SectionType = "introduction",
                    SortOrder = 1,
                    Content = @"### NASA Biological and Physical Sciences Overview
Space offers a unique research environment unavailable on Earth. By operating in near-weightlessness (microgravity, typically $10^{-4}$ to $10^{-6}\text{ g}$), scientists can effectively 'turn off' gravity-dependent phenomena:
- **Natural Convection**: Density-driven fluid motion caused by hot fluid rising and cold fluid sinking is suppressed.
- **Sedimentation**: Heavy particles, precipitates, and cellular organelles do not settle to the bottom of containers.
- **Hydrostatic Pressure**: Pressure variation due to liquid column height ceases, allowing surface tension and capillary action to dominate.
- **Containerless Processing**: Liquids can be suspended in acoustic, magnetic, or electrostatic fields without touching container walls, preventing contamination and heterogenous nucleation."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "2. Experimental Methodology & Variable Isolation",
                    SectionType = "core_concept",
                    SortOrder = 2,
                    Content = @"### Designing a Validated Space Experiment
Every credible scientific flight experiment adheres to rigorous scientific controls:
1. **Independent Variable**: The one factor deliberately varied by the researcher (e.g., gravity level $1\text{g}$ vs. $10^{-4}\text{g}$, concentration of solute, light spectrum).
2. **Dependent Variable**: The measured output that changes in response (e.g., X-ray diffraction resolution in Angstroms, cell division rate, root deviation angle).
3. **Controlled Variables**: All environmental parameters kept strictly identical between flight samples and ground controls (e.g., temperature $\pm 0.1^\circ\text{C}$, relative humidity, atmospheric composition, nutrient medium).
4. **Synchronous Ground Controls**: Ground research teams replicate the exact temperature, humidity, and radiation profiles recorded by ISS sensors with a 24- to 48-hour offset to isolate microgravity as the sole explanatory factor."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "3. Spacecraft Laboratory Payloads & Racks",
                    SectionType = "procedures",
                    SortOrder = 3,
                    Content = @"### Modular Payload Architecture
Experiments operate inside standardized International Standard Payload Racks (ISPR):
- **Microgravity Science Glovebox (MSG)**: Fully sealed negative-pressure glovebox providing two levels of physical containment for fluids, flames, and toxic chemistry.
- **European Columbus Biolab & ISS Cold Atom Lab**: Ultra-cold physics and automated cell culture centrifuges allowing 1G on-orbit control alongside microgravity samples.
- **Safety Criticality**: Toxic substances are classified into containment levels (Level 0 to Level 3) requiring redundant seals to protect the habitable cabin atmosphere."
                }
            },
            QuizQuestions = new List<AssessmentQuestion>
            {
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 1,
                    QuestionText = "Which physical phenomenon is fundamentally eliminated in an orbital microgravity laboratory?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "Density-driven natural thermal convection and particle sedimentation",
                        "Atomic brownian motion and molecular diffusion",
                        "Electromagnetic radiation from stars",
                        "Chemical covalent bonding in organic compounds"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "In microgravity, buoyancy-driven natural convection and sedimentation cease because there is virtually no gravitational force acting on density gradients."
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 2,
                    QuestionText = "Why do spaceflight researchers conduct 'Synchronous Ground Controls' on Earth?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "To guarantee that microgravity is the single isolated variable by matching all telemetry (temperature, humidity, CO2)",
                        "To save electrical power aboard the space station",
                        "Because space experiments cannot collect telemetry",
                        "To ensure the ground scientists have something to do during spacewalks"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "Synchronous ground controls replicate flight environmental conditions with a slight time offset to eliminate environmental confounds."
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 3,
                    QuestionText = "In the Microgravity Science Glovebox (MSG), why is negative atmospheric pressure maintained inside the work volume?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "So that any potential leak draws cabin air into the glovebox rather than allowing hazardous materials to escape into the crew cabin",
                        "To simulate the vacuum of outer space inside the module",
                        "To freeze biological cell cultures instantly",
                        "To prevent the astronaut's hands from sweating inside the gloves"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "Negative pressure ensures that in the event of a glove puncture or gasket breach, air flows inwards, containing hazardous gases or liquids."
                }
            },
            PracticalExercises = new List<PracticalExercise>
            {
                new()
                {
                    PracticalExerciseId = Guid.Parse("70707070-7070-7070-7070-707070707101"),
                    LessonId = lessonId,
                    ExerciseNumber = 1,
                    Title = "LAB 01 – Design a Space Experiment",
                    Scenario = "Formulate a formal flight experiment proposal. Define an objective, testable hypothesis, independent/dependent/controlled variables, payload rack containment, and ground control parameters.",
                    LearningObjective = "Formulate testable hypotheses and rigorously isolate experimental variables for microgravity investigation.",
                    InitialConditions = "{\"selectedTopic\": \"Macromolecular Crystallization\", \"independentVar\": \"Gravity Level\", \"containmentLevel\": 2}",
                    AvailableActions = "[\"SET_RESEARCH_QUESTION\", \"FORMULATE_HYPOTHESIS\", \"ISOLATE_VARIABLES\", \"SELECT_EQUIPMENT\", \"VALIDATE_PROPOSAL\"]",
                    EvaluationCriteria = "{\"hasHypothesis\": true, \"variablesComplete\": true, \"groundControlDefined\": true}",
                    SortOrder = 1
                }
            }
        };
    }

    private static Lesson CreateLesson02()
    {
        var lessonId = Guid.Parse("70707070-7070-7070-7070-707070707002");
        return new Lesson
        {
            LessonId = lessonId,
            TrainingModuleId = Module07Id,
            LessonNumber = 2,
            Title = "Microgravity Research & Physical Sciences",
            Description = "Physics of orbital weightlessness, capillary fluid mechanics, Marangoni surface-tension convection, spherical flame combustion, and high-order crystal growth.",
            Content = "Explore how microgravity transforms fluid dynamics, interfacial phenomena, crystal lattice formation, and droplet combustion.",
            EstimatedDurationMinutes = 60,
            SortOrder = 2,
            IsPublished = true,
            Sections = new List<LessonSection>
            {
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "1. Microgravity Physics: Continuous Free-Fall",
                    SectionType = "introduction",
                    SortOrder = 1,
                    Content = @"### Weightlessness vs. Absence of Gravity
A common misconception is that gravity is zero in space. At ISS orbital altitude (~410 km), Earth's gravitational acceleration is approximately $8.9\text{ m/s}^2$ (~90% of sea level).
- The spacecraft, crew, and experiments are in **continuous horizontal free fall** at orbital velocity ($v \approx 7.66\text{ km/s}$), creating an effective acceleration environment of $10^{-4}$ to $10^{-6}\text{ g}$.
- Residual accelerations originate from aerodynamic atmospheric drag, gravity gradient torques, crew exercise, and thruster firings (collectively known as **g-jitter**)."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "2. Interfacial Fluid Dynamics & Capillarity",
                    SectionType = "core_concept",
                    SortOrder = 2,
                    Content = @"### Capillary Action Dominance
In the absence of hydrostatic pressure head ($\rho g h$), surface tension and wetting contact angles govern fluid behavior:
- **Bond Number ($Bo$)**: $Bo = \frac{\Delta \rho g L^2}{\sigma}$. In microgravity, $Bo \ll 1$, meaning capillary forces overwhelm gravitational forces.
- **Marangoni Convection**: Fluid flow driven by surface tension gradients resulting from temperature or solute concentration differences across a liquid interface.
- **Vanes and Wedges**: Spacecraft propellant tanks use open capillary vanes to passively route fuel to engine inlets without pumps."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "3. Macromolecular Crystal Growth & Combustion",
                    SectionType = "procedures",
                    SortOrder = 3,
                    Content = @"### Diffusion-Controlled Solidification
1. **Protein Crystallography**: On Earth, rapid buoyant plumes toss growing protein crystals and feed them unevenly, creating lattice dislocations. In space, solute molecules reach nucleation sites purely by quiet diffusion, producing larger, more uniform crystals that yield sub-1.3 Å X-ray diffraction maps for drug development.
2. **Spherical Flame Combustion**: Without rising hot air (buoyancy), oxygen reaches fuel droplets purely through spherical diffusion, creating soot-free spherical flames that burn cooler and reveal fundamental chemical kinetics."
                }
            },
            QuizQuestions = new List<AssessmentQuestion>
            {
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 1,
                    QuestionText = "Why do objects float inside the International Space Station?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "Both the space station and everything inside it are in a state of continuous orbital free fall around Earth",
                        "Earth's gravitational force completely drops to zero once above the atmosphere",
                        "The station is pressurized with anti-gravity helium gas",
                        "Centrifugal force from the Earth's rotation cancels all mass"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "Objects float because the ISS and everything aboard are traveling horizontally fast enough (~7.66 km/s) that as they fall toward Earth, the planet curves away beneath them at the exact same rate."
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 2,
                    QuestionText = "When the Bond Number (Bo) is much less than 1 (Bo << 1), which physical force dictates fluid behavior?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "Surface tension and capillary forces",
                        "Hydrostatic gravitational pressure head",
                        "Atmospheric barometric pressure",
                        "Nuclear weak force"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "The Bond number compares gravitational body forces to surface tension forces. When Bo << 1, surface tension and capillarity completely dominate fluid mechanics."
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 3,
                    QuestionText = "How does the absence of buoyancy affect combustion of a fuel droplet in microgravity?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "Flames become spherical, symmetrical, and soot-free because oxygen transport occurs by diffusion alone",
                        "Flames immediately extinguish because oxygen cannot exist without gravity",
                        "Flames expand into a high-speed tornado vortex",
                        "Flames burn at three times higher temperature than on Earth"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "Without buoyant convection to draw hot air upward into a teardrop shape, oxygen diffuses radially inwards, resulting in spherical, low-temperature, soot-free flames."
                }
            },
            PracticalExercises = new List<PracticalExercise>
            {
                new()
                {
                    PracticalExerciseId = Guid.Parse("70707070-7070-7070-7070-707070707102"),
                    LessonId = lessonId,
                    ExerciseNumber = 2,
                    Title = "LAB 02 – Microgravity Experiment Simulator",
                    Scenario = "Simulate and compare fluid capillary climb and protein crystal growth under 1.0g (Earth) vs 10^-4g (Orbital Microgravity). Measure meniscus height, calculate diffraction limits, and identify Marangoni convective flow.",
                    LearningObjective = "Observe and quantify differences in fluid capillarity and crystal lattice growth between terrestrial and microgravity regimes.",
                    InitialConditions = "{\"gravityG\": 0.0001, \"fluidViscosity\": \"nominal\", \"crystalBatch\": \"Lysozyme\"}",
                    AvailableActions = "[\"TOGGLE_GRAVITY_REGIME\", \"INJECT_FLUID\", \"MEASURE_DIFFRACTION_LIMIT\", \"COMPARE_CRYSTAL_LATTICE\"]",
                    EvaluationCriteria = "{\"evaluatedBothRegimes\": true, \"diffractionAccuracy\": 0.95}",
                    SortOrder = 2
                }
            }
        };
    }

    private static Lesson CreateLesson03()
    {
        var lessonId = Guid.Parse("70707070-7070-7070-7070-707070707003");
        return new Lesson
        {
            LessonId = lessonId,
            TrainingModuleId = Module07Id,
            LessonNumber = 3,
            Title = "Scientific Data Collection and Interpretation",
            Description = "Quantitative sensor telemetry, digital signal noise, data filtering, trend identification, error analysis, and drawing rigorous scientific conclusions.",
            Content = "Master scientific data stewardship: telemetry ingestion, sensor calibration, identifying statistical outliers, and translating raw experimental plots into evidentiary conclusions.",
            EstimatedDurationMinutes = 60,
            SortOrder = 3,
            IsPublished = true,
            Sections = new List<LessonSection>
            {
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "1. Scientific Instrumentation & Telemetry Acquisition",
                    SectionType = "introduction",
                    SortOrder = 1,
                    Content = @"### High-Fidelity Data Streams
Modern space experiments utilize diverse sensor suites:
- **Photomultiplier Tubes & Spectrometers**: Measure photon emission, fluorescence, and absorption spectra across ultraviolet, visible, and infrared wavelengths.
- **Thermocouples & RTDs**: Platinum resistance temperature detectors monitoring thermal stability to within $\pm 0.01^\circ\text{C}$.
- **Accelerometers (SAMS & MAMS)**: Space Acceleration Measurement System recording high-frequency microgravity perturbations ($g$-jitter) from crew motion and coolant pumps."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "2. Data Quality, Outliers & Noise Filtering",
                    SectionType = "core_concept",
                    SortOrder = 2,
                    Content = @"### Distinguishing Signal from Noise
1. **Systematic Error**: Consistent calibration offsets caused by sensor drift or thermal bias. Remedied by pre- and post-flight ground calibrations.
2. **Random Error & Cosmic Ray Strikes**: High-energy protons penetrating silicon detector pixels generate single-event transient spikes (outliers).
3. **Statistical Outlier Detection**: Using the $3\sigma$ rule ($Z\text{-score} = \frac{x - \mu}{\sigma} > 3$) or Interquartile Range ($IQR$) to flag anomalous data points before calculating regression curves."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "3. Interpreting Trends & Evidence-Based Conclusions",
                    SectionType = "procedures",
                    SortOrder = 3,
                    Content = @"### Scientific Inference
- **Correlation vs. Causation**: Confirming that a measured change in a dependent variable is directly caused by the manipulated independent variable rather than unmonitored environmental drifts.
- **Hypothesis Testing**: Stating whether evidence supports, refutes, or is inconclusive regarding the null hypothesis ($H_0$), quantified by $p$-values ($p < 0.05$) and coefficient of determination ($R^2$)."
                }
            },
            QuizQuestions = new List<AssessmentQuestion>
            {
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 1,
                    QuestionText = "What typically causes single-event spike anomalies in orbital CCD camera sensors during scientific data collection?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "High-energy galactic cosmic rays or trapped solar radiation protons striking sensor pixels",
                        "The astronaut touching the telescope glass with their finger",
                        "Solar panel battery voltage dropping to zero every 5 minutes",
                        "Microscopic space dust scratching the memory chip"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "Cosmic rays and solar energetic protons deposit ionization charge as they pass through silicon pixel matrices, resulting in bright single-event transient spikes."
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 2,
                    QuestionText = "When evaluating experimental telemetry, what is the primary purpose of calculating the Z-score for each data point?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "To identify statistical outliers that deviate significantly from the mean distribution",
                        "To convert measurements into Celsius degrees",
                        "To automatically award high grades to the student",
                        "To compress image files for radio transmission"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "The Z-score measures how many standard deviations an observation lies from the dataset mean, identifying outliers that warrant investigation."
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 3,
                    QuestionText = "If a dataset displays a strong correlation ($R^2 = 0.94$) between time in microgravity and cell wall thickness, what must a researcher establish before claiming causation?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "Verify that all controlled variables (temperature, nutrition, oxygen) remained constant and no confounding factor was present",
                        "Publish the paper immediately without running a ground control",
                        "Assume correlation automatically proves causation in spaceflight",
                        "Discard the data if it does not match expectations"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "Rigorous scientific research requires proving that no uncontrolled confounding environmental variable caused the observed change before claiming causation."
                }
            },
            PracticalExercises = new List<PracticalExercise>
            {
                new()
                {
                    PracticalExerciseId = Guid.Parse("70707070-7070-7070-7070-707070707103"),
                    LessonId = lessonId,
                    ExerciseNumber = 3,
                    Title = "LAB 03 – Scientific Data Analysis",
                    Scenario = "Ingest a raw flight telemetry dataset from an orbital crystal growth and plant growth run. Identify transient cosmic ray sensor anomalies, compute statistical means and standard deviations, fit regression curves, and evaluate whether data supports the research hypothesis.",
                    LearningObjective = "Filter telemetry noise, compute descriptive statistics, and interpret experimental trends against scientific hypotheses.",
                    InitialConditions = "{\"datasetId\": \"DATASET_CRYSTAL_01\", \"rawPoints\": 16, \"containsAnomalies\": true}",
                    AvailableActions = "[\"FLAG_OUTLIERS\", \"APPLY_LOWPASS_FILTER\", \"COMPUTE_STATISTICS\", \"CALCULATE_R_SQUARED\", \"SUBMIT_ANALYSIS\"]",
                    EvaluationCriteria = "{\"outliersCorrectlyFlagged\": true, \"statsCalculated\": true}",
                    SortOrder = 3
                }
            }
        };
    }

    private static Lesson CreateLesson04()
    {
        var lessonId = Guid.Parse("70707070-7070-7070-7070-707070707004");
        return new Lesson
        {
            LessonId = lessonId,
            TrainingModuleId = Module07Id,
            LessonNumber = 4,
            Title = "Space Biology Fundamentals",
            Description = "Biological adaptations to spaceflight, plant gravitropism and phototropism, cellular mechanotransduction, human musculoskeletal deconditioning, and microbial behavior.",
            Content = "Investigate how living organisms—from Arabidopsis plants and bacteria to human astronauts—sense and adapt to altered gravitational environments.",
            EstimatedDurationMinutes = 60,
            SortOrder = 4,
            IsPublished = true,
            Sections = new List<LessonSection>
            {
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "1. Cellular Mechanotransduction & Graviperception",
                    SectionType = "introduction",
                    SortOrder = 1,
                    Content = @"### How Cells Feel Gravity
Every biological organism on Earth evolved under a constant $1\text{g}$ gravitational vector:
- **Mechanotransduction**: The biochemical process by which cells convert mechanical forces (stretch, shear, tension, gravitational pull) into intracellular chemical signaling cascades.
- **Cytoskeletal Tension**: Actin microfilaments and microtubules experience reduced mechanical load in microgravity, altering nuclear morphology, chromatin organization, and gene expression."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "2. Plant Gravitropism & Space Agriculture",
                    SectionType = "core_concept",
                    SortOrder = 2,
                    Content = @"### Starch-Statolith Hypothesis
1. **Root Cap Statocytes**: Plant root tips contain specialized cells possessing dense starch-filled organelles called **amyloplasts** (statoliths).
2. **Gravitropic Bending**: On Earth, statoliths rapidly sediment toward the lower membrane within minutes, activating auxin efflux carriers (PIN proteins) that direct the plant hormone auxin to accumulate on the lower root side, inhibiting cell elongation and causing the root to bend downward (+ gravitropism).
3. **Microgravity Behavior**: In space, statoliths float freely. Roots exhibit waved circumnutation unless guided by **phototropism** (directional blue/red LED illumination) and **hydrotropism** (growing toward moisture gradients in substrate)."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "3. Human Physiology & Microbial Adaptations",
                    SectionType = "procedures",
                    SortOrder = 3,
                    Content = @"### Long-Duration Spaceflight Adaptations
- **Bone Mineral Density**: Weight-bearing bones lose $1.0\text{--}1.5\%$ of bone mineral density per month in microgravity due to osteoclast upregulation and osteoblast suppression. Countermeasured by resistive exercise (ARED).
- **Fluid Redistribution (Cephalad Shift)**: ~2 liters of interstitial fluid shift from the lower limbs toward the head and chest, driving facial puffiness and Spaceflight-Associated Neuro-ocular Syndrome (SANS).
- **Microbial Virulence**: Opportunistic bacteria (e.g., *S. epidermidis*, *Pseudomonas*) often produce thicker extracellular polymeric substance (EPS) biofilms in low-shear space environments, increasing biocide tolerance."
                }
            },
            QuizQuestions = new List<AssessmentQuestion>
            {
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 1,
                    QuestionText = "According to the starch-statolith hypothesis, what role do amyloplasts play in plant root gravitropism?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "They act as dense gravity sensors that sediment toward the bottom of root cells, triggering asymmetric auxin hormone distribution",
                        "They absorb water directly from the air like miniature sponges",
                        "They convert sunlight into electrical power for root cell division",
                        "They generate heat to prevent root frost in space"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "Amyloplasts are heavy starch-filled plastids that sediment in response to gravity, physically initiating the signaling cascade that directs root growth downward."
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 2,
                    QuestionText = "Why do opportunistic bacterial biofilms often become thicker in the microgravity environment of a spacecraft?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "The absence of gravity-driven convective fluid shearing allows undisturbed 3D pillar architectures to develop with elevated extracellular matrix",
                        "Bacteria absorb cosmic rays and turn into giant super-organisms",
                        "Bacteria cannot reproduce in microgravity",
                        "Astronauts do not clean their instruments in space"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "Low-shear microgravity enables biofilms to expand into three-dimensional columnar structures with thick protective extracellular polymeric substance (EPS) matrices."
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 3,
                    QuestionText = "What primary operational countermeasure protects astronauts from progressive bone mineral density loss during long-duration orbital missions?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "Daily heavy resistive exercise loading (e.g., ARED machine) simulating mechanical ground strain",
                        "Sleeping 16 hours per day in total darkness",
                        "Drinking 10 liters of pure salt water every morning",
                        "Turning off the cabin air fans to increase atmospheric pressure"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "Mechanical strain loading via heavy resistive exercise (like NASA's Advanced Resistive Exercise Device) stimulates osteocytes to maintain bone mineral matrix."
                }
            },
            PracticalExercises = new List<PracticalExercise>
            {
                new()
                {
                    PracticalExerciseId = Guid.Parse("70707070-7070-7070-7070-707070707104"),
                    LessonId = lessonId,
                    ExerciseNumber = 4,
                    Title = "LAB 04 – Space Biology Investigation",
                    Scenario = "Monitor simulated Arabidopsis thaliana seedlings in the Advanced Plant Habitat. Measure root vector deviations across 7 days, evaluate statolith positioning in root columella cells, and quantify bone density loss rates under varying exercise countermeasures.",
                    LearningObjective = "Analyze plant gravitropic responses and cellular mechanotransduction in microgravity.",
                    InitialConditions = "{\"specimen\": \"Arabidopsis thaliana\", \"lighting\": \"Directional Blue LED\", \"growthDays\": 7}",
                    AvailableActions = "[\"INSPECT_ROOT_MORPHOLOGY\", \"MEASURE_STATOLITH_POSITION\", \"ADJUST_LIGHTING_REGIME\", \"ANALYZE_AUXIN_GRADIENT\"]",
                    EvaluationCriteria = "{\"morphologyEvaluated\": true, \"phototropismUnderstood\": true}",
                    SortOrder = 4
                }
            }
        };
    }

    private static Lesson CreateLesson05()
    {
        var lessonId = Guid.Parse("70707070-7070-7070-7070-707070707005");
        return new Lesson
        {
            LessonId = lessonId,
            TrainingModuleId = Module07Id,
            LessonNumber = 5,
            Title = "Planetary Science & Sample Research",
            Description = "Scientific investigation of the Moon and Mars, in-situ reflectance spectroscopy, core drill stratigraphy, identifying ancient aqueous minerals, and biosignature limits.",
            Content = "Learn how planetary geologists and astrobiologists inspect regolith cores, analyze mineral spectra, and assess evidence for past habitability without jumping to unfounded conclusions.",
            EstimatedDurationMinutes = 60,
            SortOrder = 5,
            IsPublished = true,
            Sections = new List<LessonSection>
            {
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "1. Planetary Spectroscopy & Mineral Signatures",
                    SectionType = "introduction",
                    SortOrder = 1,
                    Content = @"### In-Situ Analytical Tools
Planetary science relies on multi-spectral and hyperspectral remote sensing:
- **Reflectance Spectroscopy ($0.4\text{--}2.5\,\mu\text{m}$)**: Solar light reflected from surface minerals reveals electronic and vibrational transitions.
  - **Pyroxene & Olivine**: Characteristic broad absorption troughs near $0.95\,\mu\text{m}$ and $1.05\,\mu\text{m}$ diagnostic of basaltic igneous rocks.
  - **Phyllosilicates (Clays)**: Sharp absorption bands at $1.4\,\mu\text{m}$ ($\text{O-H}$ stretch) and $1.9\,\mu\text{m}$ ($\text{H}_2\text{O}$ combination band), indicating sustained liquid water interaction.
  - **Hydrated Sulfates**: Diagnostic features at $1.9\,\mu\text{m}$ and $2.4\,\mu\text{m}$ indicative of acidic evaporative lakes."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "2. Stratigraphy & Core Drill Analysis",
                    SectionType = "core_concept",
                    SortOrder = 2,
                    Content = @"### Deciphering Planetary History
- **Law of Superposition**: In undisturbed sedimentary layers, deeper stratigraphic horizons represent older depositional periods.
- **Hermetic Core Curation**: Planetary cores must be extracted without mechanical shattering, sealed hermetically in titanium sleeves, and maintained at sub-freezing temperatures to preserve volatile compounds (e.g., water ice, trapped clathrates)."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "3. Biosignatures & Scientific Skepticism",
                    SectionType = "procedures",
                    SortOrder = 3,
                    Content = @"### Extraordinary Claims Require Extraordinary Evidence
A potential **biosignature** is any substance, structure, or pattern whose origin requires a biological agent:
1. **Morphological Features**: Microscopic filaments or cell-like shapes can easily be formed by abiotic hydrothermal crystallization (e.g., silica biomorphs).
2. **Organic Carbon**: Polycyclic aromatic hydrocarbons (PAHs) and amino acids can be delivered by carbonaceous chondrite meteorites without biology.
3. **Falsification Protocol**: Scientists must exhaust all non-biological (abiotic) geochemical hypotheses before claiming evidence of extraterrestrial life."
                }
            },
            QuizQuestions = new List<AssessmentQuestion>
            {
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 1,
                    QuestionText = "In planetary reflectance spectroscopy, what does a distinct absorption doublet at 1.4 µm and 1.9 µm indicate in a Martian rock sample?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "The presence of hydrated phyllosilicate minerals (clays) that formed in past liquid water",
                        "The sample is made of pure metallic gold",
                        "The rock was recently struck by lightning",
                        "The spectrometer laser has run out of battery"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "The 1.4 µm (metal-OH) and 1.9 µm (H2O molecule) vibrational absorption bands definitively indicate hydrated phyllosilicates formed in past aqueous environments."
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 2,
                    QuestionText = "Why must planetary scientists reject 'morphological shape alone' as conclusive evidence of ancient Martian microfossils?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "Abiotic geochemical reactions and hydrothermal silica precipitation can create self-assembling structures that look identical to cells",
                        "Microscopes in space cannot resolve biological cells",
                        "Bacteria cannot have round or rod shapes",
                        "NASA flight rules do not permit looking at shapes"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "Abiotic mineral self-assembly (silica-carbonate biomorphs) frequently creates organic-looking cellular shapes without any living biology."
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 3,
                    QuestionText = "What is the primary scientific reason for maintaining retrieved planetary core samples at sub-freezing temperatures during curation?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "To prevent the sublimation and loss of volatile trapped gases and ancient water ice",
                        "To prevent the titanium tube from expanding and exploding",
                        "To make the rocks easier to polish with sandpaper",
                        "To keep the rocks sterile from astronaut skin contact"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "Sub-freezing curation prevents volatile compounds, hydrated salts, and delicate trapped ice from vaporizing before laboratory mass spectrometry."
                }
            },
            PracticalExercises = new List<PracticalExercise>
            {
                new()
                {
                    PracticalExerciseId = Guid.Parse("70707070-7070-7070-7070-707070707105"),
                    LessonId = lessonId,
                    ExerciseNumber = 5,
                    Title = "LAB 05 – Planetary Research Mission",
                    Scenario = "Analyze spectral reflectance datasets from a Lunar South Pole trench and a Mars Jezero Crater core sample. Identify mineral absorption bands at 0.95 µm and 1.9 µm, assess past aqueous habitability, and distinguish confirmed minerals from unproven biosignatures.",
                    LearningObjective = "Interpret planetary reflectance spectra and evaluate evidence for past aqueous environments with scientific rigor.",
                    InitialConditions = "{\"target\": \"Mars Jezero Crater\", \"sampleDepthCm\": 18.5, \"spectrometer\": \"VNIR (400-2500 nm)\"}",
                    AvailableActions = "[\"LOAD_SPECTRAL_CURVE\", \"IDENTIFY_ABSORPTION_TROUGHS\", \"CORRELATE_MINERAL_LIBRARY\", \"EVALUATE_AQUEOUS_EVIDENCE\"]",
                    EvaluationCriteria = "{\"claysIdentified\": true, \"scientificCautionApplied\": true}",
                    SortOrder = 5
                }
            }
        };
    }

    private static Lesson CreateLesson06()
    {
        var lessonId = Guid.Parse("70707070-7070-7070-7070-707070707006");
        return new Lesson
        {
            LessonId = lessonId,
            TrainingModuleId = Module07Id,
            LessonNumber = 6,
            Title = "Scientific Reporting and Communication",
            Description = "Standard IMRAD structure for peer-reviewed science, presenting data visualizations, objective discussion of limitations, avoiding bias, and authoritative citations.",
            Content = "Master the art of scientific communication: writing structured research reports with quantitative figures, discussion of uncertainty, and peer-reviewed citations.",
            EstimatedDurationMinutes = 60,
            SortOrder = 6,
            IsPublished = true,
            Sections = new List<LessonSection>
            {
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "1. The Standard IMRAD Scientific Framework",
                    SectionType = "introduction",
                    SortOrder = 1,
                    Content = @"### Anatomy of a Peer-Reviewed Paper
Aerospace research adheres to the universal IMRAD publication architecture:
- **Introduction & Background**: States the core research question, real-world rationale, and review of prior literature.
- **Hypothesis**: Precise, falsifiable statement predicting dependent variable behavior under independent variable manipulation.
- **Methodology & Conditions**: Exhaustive operational recipe allowing independent scientists to replicate the experiment identically.
- **Results**: Factual presentation of data, figures, and statistical summaries without editorial interpretation.
- **Discussion & Limitations**: Interprets results, addresses anomalies, and transparently acknowledges hardware constraints and sample size bounds.
- **Conclusion & References**: Succinct synthesis of findings supported by peer-reviewed citations."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "2. Data Visualization Best Practices",
                    SectionType = "core_concept",
                    SortOrder = 2,
                    Content = @"### Clear, Honest Graphical Communication
1. **Axis Labels & Units**: Every graph must feature clear physical units (e.g., 'Diffraction Resolution limit ($\text{\AA}$)', 'Root Deviation ($^\circ$)').
2. **Error Bars**: Include standard deviation ($\pm 1\sigma$) or standard error of the mean ($SEM$) to display experimental measurement uncertainty.
3. **Zero Baselines**: Avoid misleading cropped axes that exaggerate minor variations.
4. **Colorblind Accessibility**: Utilize high-contrast palettes (e.g., Viridis, Okabe-Ito) distinguishable by all researchers."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "3. Objectivity, Limitations & Authoritative Citations",
                    SectionType = "procedures",
                    SortOrder = 3,
                    Content = @"### Integrity in Scientific Publishing
- **Never Fabricate Data**: Reporting negative or inconclusive results is as valuable to science as confirming a hypothesis.
- **Addressing Limitations**: Stating hardware bounds (e.g., 'limited to 8 sample wells', 'g-jitter was not continuously isolated') reinforces paper credibility.
- **Authoritative Citations**: Cite verified literature from NASA Technical Reports Server (NTRS), npj Microgravity, or peer-reviewed journals rather than unverified blogs."
                }
            },
            QuizQuestions = new List<AssessmentQuestion>
            {
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 1,
                    QuestionText = "In the standard IMRAD scientific reporting structure, what does the acronym stand for?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "Introduction, Methods, Results, And Discussion",
                        "International Mission Research And Discovery",
                        "Input, Measurement, Reflection, And Demonstration",
                        "Investigation, Mathematics, Review, And Delivery"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "IMRAD stands for Introduction, Methods, Results, And Discussion—the universal structure for scientific publications."
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 2,
                    QuestionText = "Why is it mandatory for a scientific paper to include an explicit 'Limitations' section?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "To honestly state constraints (e.g., sample size, sensor accuracy, microgravity jitter) so conclusions are not overstated",
                        "Because editors require a minimum word count",
                        "To apologize to the scientific community for running the experiment",
                        "To explain why the experiment was cancelled"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "The limitations section transparently describes the boundary conditions and uncertainties of the experiment, preventing overstated conclusions."
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 3,
                    QuestionText = "What distinguishes a primary scientific citation from an unverified secondary source?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "A peer-reviewed journal article or NASA Technical Report detailing the original experimental data and methodology",
                        "A viral post on social media with many likes",
                        "An anonymous discussion board comment",
                        "A marketing brochure for laboratory equipment"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "Primary scientific citations originate from peer-reviewed journals or official institutional technical repositories where methodology and data are scrutinized by independent experts."
                }
            },
            PracticalExercises = new List<PracticalExercise>
            {
                new()
                {
                    PracticalExerciseId = Guid.Parse("70707070-7070-7070-7070-707070707106"),
                    LessonId = lessonId,
                    ExerciseNumber = 6,
                    Title = "LAB 06 – Scientific Research Report",
                    Scenario = "Compile your experimental findings from your space science investigations into a complete, structured research paper. Fill out all sections (Objective, Background, Hypothesis, Methodology, Observations, Charts, Limitations, Conclusion), cite official references, and submit for peer review evaluation.",
                    LearningObjective = "Author a formal scientific research report that adheres to peer-reviewed standards and presents honest evidence-based conclusions.",
                    InitialConditions = "{\"reportTitle\": \"Diffusion-Limited Protein Crystallography in Orbital Microgravity\", \"sectionsCount\": 12}",
                    AvailableActions = "[\"DRAFT_HYPOTHESIS\", \"INSERT_DATA_TABLE\", \"PLOT_FIGURE\", \"WRITE_DISCUSSION\", \"ADD_CITATIONS\", \"SUBMIT_FOR_REVIEW\"]",
                    EvaluationCriteria = "{\"allSectionsComplete\": true, \"validCitationsIncluded\": true, \"minPassScore\": 70}",
                    SortOrder = 6
                }
            }
        };
    }
}
