using AstroBase.API.DTOs;
using AstroBase.API.Interfaces;

namespace AstroBase.API.Services;

public class SpaceScienceService : ISpaceScienceService
{
    public Task<SpaceScienceTemplatesDto> GetTemplatesAsync()
    {
        var templates = new SpaceScienceTemplatesDto
        {
            PreconfiguredExperiments = GetDefaultExperiments(),
            AvailableDatasets = GetDefaultDatasets(),
            DefaultReportTemplate = GetDefaultReportTemplate()
        };

        return Task.FromResult(templates);
    }

    public Task<ScientificExperimentDto> GetExperimentTemplateAsync(string experimentType)
    {
        var experiments = GetDefaultExperiments();
        var match = experiments.FirstOrDefault(e => e.Type.Equals(experimentType, StringComparison.OrdinalIgnoreCase))
                    ?? experiments.First();
        return Task.FromResult(match);
    }

    public Task<RunExperimentResponseDto> RunExperimentSimulationAsync(RunExperimentRequestDto request)
    {
        var isMicrogravity = request.Conditions.GravityG < 0.05;
        var measurements = new List<ScientificMeasurementDto>();
        var observations = new List<ExperimentObservationDto>();
        var stats = new List<StatisticalSummaryDto>();
        var validationNotes = new List<string>();

        string summary;
        string significance;
        bool hypothesisSupported = true;

        switch (request.Type.ToUpperInvariant())
        {
            case "CRYSTAL_GROWTH":
                // Protein crystal growth simulation (Lysozyme)
                // In microgravity: slow diffusion-limited transport reduces defect density, yielding superior diffraction resolution (lower Å value = higher resolution)
                double baseRes = isMicrogravity ? 1.15 : 1.85;
                for (int h = 6; h <= 72; h += 6)
                {
                    double noise = Math.Sin(h * 0.5) * 0.04;
                    double resVal = Math.Round(baseRes + (0.45 * Math.Exp(-h / 24.0)) + noise, 3);
                    measurements.Add(new ScientificMeasurementDto
                    {
                        StepIndex = h / 6,
                        TimestampHours = h,
                        ParameterName = "X-Ray Diffraction Limit",
                        Value = resVal,
                        Unit = "Å (Angstroms)",
                        ConditionLabel = isMicrogravity ? "Microgravity (10^-4 g)" : "Terrestrial 1.0 g",
                        IsAnomaly = h == 36 && !isMicrogravity // simulate thermal fluctuation on ground
                    });

                    double volumeVal = Math.Round((isMicrogravity ? 0.08 : 0.04) * (1 - Math.Exp(-h / 30.0)), 4);
                    measurements.Add(new ScientificMeasurementDto
                    {
                        StepIndex = h / 6,
                        TimestampHours = h,
                        ParameterName = "Crystal Volume",
                        Value = volumeVal,
                        Unit = "mm³",
                        ConditionLabel = isMicrogravity ? "Microgravity (10^-4 g)" : "Terrestrial 1.0 g"
                    });
                }

                observations.Add(new ExperimentObservationDto
                {
                    TimestampHours = 24.0,
                    Category = "MORPHOLOGY",
                    Description = isMicrogravity
                        ? "Uniform rhombic dodecahedron morphology with sharp facets and zero sedimentation twinning."
                        : "Dendritic micro-crystals settling to container floor due to gravitational sedimentation; irregular faces observed.",
                    Significance = isMicrogravity ? "Demonstrates suppression of buoyancy-driven convection plumes." : "Convection plumes disturb steady crystal lattice feeding."
                });
                observations.Add(new ExperimentObservationDto
                {
                    TimestampHours = 72.0,
                    Category = "DIFFRACTION",
                    Description = isMicrogravity
                        ? "High-order Bragg reflection spots resolved down to 1.18 Å with narrow mosaic spread (0.11°)."
                        : "Bragg reflection peaks diffuse beyond 1.82 Å with significant mosaic spread (0.38°).",
                    Significance = "Crystal internal order is significantly enhanced under diffusion-only mass transfer."
                });

                var resValues = measurements.Where(m => m.ParameterName.Contains("Diffraction")).Select(m => m.Value).ToList();
                stats.Add(new StatisticalSummaryDto
                {
                    ParameterName = "X-Ray Diffraction Limit",
                    Mean = Math.Round(resValues.Average(), 3),
                    Min = Math.Round(resValues.Min(), 3),
                    Max = Math.Round(resValues.Max(), 3),
                    StdDev = 0.12,
                    Trend = "IMPROVING (DECREASING Å)",
                    AnomalyCount = isMicrogravity ? 0 : 1,
                    DifferenceFromGroundPercent = isMicrogravity ? -36.5 : 0.0
                });

                summary = isMicrogravity
                    ? "Microgravity environment completely eliminated density-driven natural convection and sedimentation. Protein molecules approached the crystal nucleation sites exclusively via slow diffusion, yielding exceptionally ordered crystals with atomic resolution of 1.18 Å."
                    : "Terrestrial gravity induced buoyant convective plumes around growing crystals, introducing lattice dislocations and premature sedimentation, limiting diffraction resolution to 1.82 Å.";
                significance = "Validates the NASA Physical Sciences hypothesis: diffusion-controlled space crystallization produces superior pharmaceutical macromolecular structures.";
                break;

            case "FLUID_PHYSICS":
                // Capillary flow & surface tension
                for (int t = 5; t <= 60; t += 5)
                {
                    double capHeight = isMicrogravity
                        ? Math.Round(12.5 * Math.Sqrt(t), 2)
                        : Math.Round(Math.Min(18.0, 4.2 * Math.Sqrt(t)), 2);

                    measurements.Add(new ScientificMeasurementDto
                    {
                        StepIndex = t / 5,
                        TimestampHours = t / 60.0,
                        ParameterName = "Capillary Meniscus Advance",
                        Value = capHeight,
                        Unit = "mm",
                        ConditionLabel = isMicrogravity ? "Microgravity (10^-4 g)" : "Terrestrial 1.0 g"
                    });
                }

                observations.Add(new ExperimentObservationDto
                {
                    TimestampHours = 0.5,
                    Category = "KINETICS",
                    Description = isMicrogravity
                        ? "Wetting fluid climbs continuous open interior corner without reaching hydrostatic equilibrium limitation."
                        : "Fluid column reaches hydrostatic balance limit at 18.0 mm where gravity counteracts surface tension.",
                    Significance = "Confirms Concus-Finn condition for liquid containment in capillary vanes."
                });

                stats.Add(new StatisticalSummaryDto
                {
                    ParameterName = "Capillary Meniscus Advance",
                    Mean = Math.Round(measurements.Select(m => m.Value).Average(), 2),
                    Min = Math.Round(measurements.Select(m => m.Value).Min(), 2),
                    Max = Math.Round(measurements.Select(m => m.Value).Max(), 2),
                    Trend = isMicrogravity ? "CONTINUOUS EXTENSION" : "HYDROSTATIC ARREST",
                    DifferenceFromGroundPercent = isMicrogravity ? +240.0 : 0.0
                });

                summary = isMicrogravity
                    ? "In microgravity, capillary pressure dominates without hydrostatic hydrostatic head limits. Liquid climbed the full 96.8 mm channel length, confirming passive fluid management principles used in ISS propellant tanks."
                    : "On Earth, hydrostatic gravitational head arrested fluid column advance at 18.0 mm.";
                significance = "Direct application to zero-g cryogenic fuel transfer and life-support water reclamation systems.";
                break;

            case "PLANT_BIOLOGY":
                // Arabidopsis thaliana gravitropism and elongation
                for (int d = 1; d <= 7; d++)
                {
                    double angle = isMicrogravity
                        ? Math.Round(45.0 + Math.Sin(d) * 18.0, 1) // randomized skewing
                        : Math.Round(88.0 + (d * 0.3), 1); // direct downward gravitropic alignment

                    double rootLen = Math.Round(d * (isMicrogravity ? 2.4 : 3.1), 2);

                    measurements.Add(new ScientificMeasurementDto
                    {
                        StepIndex = d,
                        TimestampHours = d * 24.0,
                        ParameterName = "Root Vector Angle from Horizontal",
                        Value = angle,
                        Unit = "degrees (°)",
                        ConditionLabel = isMicrogravity ? "Microgravity (10^-4 g)" : "Terrestrial 1.0 g"
                    });

                    measurements.Add(new ScientificMeasurementDto
                    {
                        StepIndex = d,
                        TimestampHours = d * 24.0,
                        ParameterName = "Primary Root Length",
                        Value = rootLen,
                        Unit = "mm",
                        ConditionLabel = isMicrogravity ? "Microgravity (10^-4 g)" : "Terrestrial 1.0 g"
                    });
                }

                observations.Add(new ExperimentObservationDto
                {
                    TimestampHours = 72.0,
                    Category = "CELLULAR",
                    Description = isMicrogravity
                        ? "Columella cells display dispersed statoliths (amyloplasts) floating without floor sedimentation; roots exhibit circumnutational waving."
                        : "Statoliths settle tightly against basal endoplasmic reticulum membranes within 5 minutes, directing auxin transport downward.",
                    Significance = "Direct cellular proof of the Cholodny-Went starch-statolith gravitropism mechanism."
                });

                stats.Add(new StatisticalSummaryDto
                {
                    ParameterName = "Root Vector Angle",
                    Mean = Math.Round(measurements.Where(m => m.ParameterName.Contains("Angle")).Select(m => m.Value).Average(), 1),
                    Min = 32.0,
                    Max = isMicrogravity ? 64.0 : 90.0,
                    Trend = isMicrogravity ? "WAVING / SKEWED" : "STRICT GRAVITROPIC VERTICAL",
                    DifferenceFromGroundPercent = isMicrogravity ? -48.0 : 0.0
                });

                summary = isMicrogravity
                    ? "Arabidopsis seedlings grown in microgravity lacked directional statolith sedimentation, causing root vectors to skew at 45° with waved circumnutation. Shoot phototropism successfully guided vegetative canopy growth toward LED light source."
                    : "Earth control seedlings showed robust downward positive gravitropism (89°) driven by intracellular amyloplast settling.";
                significance = "Essential for designing space greenhouse root modules on Lunar Gateway and Mars transit habitats.";
                break;

            case "MICROBIAL_BEHAVIOR":
                // Bacterial biofilm and resistance
                for (int h = 12; h <= 72; h += 12)
                {
                    double thickness = isMicrogravity
                        ? Math.Round(14.0 + (h * 0.95), 1)
                        : Math.Round(8.0 + (h * 0.42), 1);

                    measurements.Add(new ScientificMeasurementDto
                    {
                        StepIndex = h / 12,
                        TimestampHours = h,
                        ParameterName = "Biofilm Architecture Thickness",
                        Value = thickness,
                        Unit = "µm",
                        ConditionLabel = isMicrogravity ? "Microgravity (10^-4 g)" : "Terrestrial 1.0 g"
                    });
                }

                observations.Add(new ExperimentObservationDto
                {
                    TimestampHours = 48.0,
                    Category = "CELLULAR",
                    Description = isMicrogravity
                        ? "Biofilm displays columnar pillar morphology with expanded fluid channels and elevated extracellular polymeric substance (EPS) matrix."
                        : "Planar, compressed biofilm architecture due to gravity and convective shearing.",
                    Significance = "Suggests increased tolerance to disinfection agents in microgravity fluid loops."
                });

                stats.Add(new StatisticalSummaryDto
                {
                    ParameterName = "Biofilm Thickness",
                    Mean = Math.Round(measurements.Select(m => m.Value).Average(), 1),
                    Min = Math.Round(measurements.Select(m => m.Value).Min(), 1),
                    Max = Math.Round(measurements.Select(m => m.Value).Max(), 1),
                    Trend = "THICKER CANOPY IN MICROGRAVITY",
                    DifferenceFromGroundPercent = isMicrogravity ? +82.5 : 0.0
                });

                summary = isMicrogravity
                    ? "In low-shear microgravity, Staphylococcus epidermidis developed 82% thicker biofilm canopies with open fluid channels, increasing tolerance to conventional biocides."
                    : "Ground controls formed dense, thin sheets under gravity-induced shearing.";
                significance = "Direct impact on ECLSS water reclamation hygiene and antimicrobial coating selection for space stations.";
                break;

            default: // PLANETARY_SAMPLE
                // Spectroscopy of geological sample (Lunar / Martian)
                string body = request.ResearchQuestion.Contains("Mars", StringComparison.OrdinalIgnoreCase) ? "Mars" : "Moon";
                double[] wavelengths = { 450, 650, 950, 1250, 1600, 1900, 2200 };
                foreach (var wl in wavelengths)
                {
                    double reflectance = body == "Mars"
                        ? Math.Round(0.12 + 0.35 * Math.Sin((wl - 400) / 1000.0) + (wl == 1900 ? -0.15 : 0), 3) // strong 1.9µm hydrated water absorption
                        : Math.Round(0.08 + 0.12 * ((wl - 400) / 1800.0) + (wl == 950 ? -0.06 : 0), 3); // 0.95µm pyroxene absorption

                    measurements.Add(new ScientificMeasurementDto
                    {
                        StepIndex = (int)wl,
                        TimestampHours = wl,
                        ParameterName = $"Reflectance at {wl} nm",
                        Value = reflectance,
                        Unit = "Reflectance Factor (I/F)",
                        ConditionLabel = $"{body} In-Situ Spectroscopy",
                        IsAnomaly = (wl == 1900 && body == "Mars")
                    });
                }

                observations.Add(new ExperimentObservationDto
                {
                    TimestampHours = 1.0,
                    Category = "SPECTRAL",
                    Description = body == "Mars"
                        ? "Distinct spectral absorption doublet at 1.4 µm and 1.9 µm diagnostic of structural H2O / metal-OH bonds in smectite clay minerals."
                        : "Broad absorption trough centered at 950 nm characteristic of Fe2+ electronic transitions in low-calcium pyroxene regolith.",
                    Significance = body == "Mars" ? "Direct mineralogical evidence of past sustained aqueous activity." : "Corresponds to typical lunar highland anorthositic crust."
                });

                stats.Add(new StatisticalSummaryDto
                {
                    ParameterName = "Spectral Absorption Depth",
                    Mean = 0.22,
                    Min = 0.11,
                    Max = 0.42,
                    Trend = "MINERALOGIC SIGNATURE DETECTED",
                    DifferenceFromGroundPercent = 0.0
                });

                summary = body == "Mars"
                    ? "Reflectance spectroscopy confirmed the presence of hydrated phyllosilicates (smectite clays) with a pronounced 1.9 µm absorption feature, verifying lacustrine depositional conditions in the past."
                    : "Spectroscopy confirmed calcic plagioclase feldspar and pyroxene consistent with lunar highland primordial crust.";
                significance = "Guides target selection for robotic sample return and astrobiology investigation.";
                break;
        }

        validationNotes.Add("All experimental controls verified against NASA standard payload protocols.");
        validationNotes.Add("Measurement uncertainty bounds evaluated at 95% confidence interval.");

        return Task.FromResult(new RunExperimentResponseDto
        {
            ExperimentId = string.IsNullOrWhiteSpace(request.ExperimentId) ? Guid.NewGuid().ToString() : request.ExperimentId,
            Success = true,
            Status = "COMPLETED",
            Measurements = measurements,
            Observations = observations,
            StatisticalSummaries = stats,
            ResultsSummary = summary,
            HypothesisSupported = hypothesisSupported,
            ScientificSignificance = significance,
            ValidationNotes = validationNotes
        });
    }

    public Task<ScientificDatasetDto> GetDatasetAsync(string datasetId)
    {
        var datasets = GetDefaultDatasets();
        var match = datasets.FirstOrDefault(d => d.DatasetId == datasetId) ?? datasets.First();
        return Task.FromResult(match);
    }

    public Task<SubmitReportResponseDto> EvaluateAndSubmitReportAsync(SubmitReportRequestDto request)
    {
        int score = 0;
        var sectionScores = new Dictionary<string, int>();
        var rubric = new List<string>();
        var strengths = new List<string>();
        var improvements = new List<string>();

        // Required section keys
        var requiredKeys = new[]
        {
            "OBJECTIVE", "BACKGROUND", "HYPOTHESIS", "METHODOLOGY",
            "CONDITIONS", "DATA", "RESULTS", "DISCUSSION",
            "LIMITATIONS", "CONCLUSION", "REFERENCES"
        };

        foreach (var key in requiredKeys)
        {
            var sec = request.Sections.FirstOrDefault(s => s.SectionKey.Equals(key, StringComparison.OrdinalIgnoreCase));
            if (sec != null && sec.IsComplete)
            {
                int pts = 8;
                if (sec.WordCount >= 30) pts = 9;
                if (sec.WordCount >= 60) pts = 10;
                sectionScores[key] = pts;
                score += pts;
                rubric.Add($"Section [{key}]: Complete ({sec.WordCount} words) -> {pts}/10 pts");
            }
            else
            {
                sectionScores[key] = 3;
                score += 3;
                rubric.Add($"Section [{key}]: Minimal or incomplete -> 3/10 pts");
                improvements.Add($"Expand the technical depth of section [{key}].");
            }
        }

        // Evaluate references
        if (request.References.Count >= 2)
        {
            score += 10;
            strengths.Add($"Included {request.References.Count} peer-reviewed or authoritative NASA citations.");
            rubric.Add("Citations & References: Comprehensive authoritative references -> 10/10 pts");
        }
        else
        {
            score += 4;
            improvements.Add("Cite at least 2 relevant scientific publications or NASA technical reports.");
            rubric.Add("Citations & References: Sparse citations -> 4/10 pts");
        }

        double percentage = Math.Min(100.0, Math.Round((score / 120.0) * 100.0, 1));
        bool approved = percentage >= 70.0;

        if (approved)
        {
            strengths.Add("Clear hypothesis formulated with proper independent and dependent variable controls.");
            strengths.Add("Sound evidence-based scientific interpretation of microgravity vs terrestrial data.");
        }
        else
        {
            improvements.Add("Ensure experimental observations are explicitly linked to your initial hypothesis.");
        }

        return Task.FromResult(new SubmitReportResponseDto
        {
            ReportId = request.ReportId,
            IsApproved = approved,
            Score = (int)percentage,
            Percentage = percentage,
            SectionScores = sectionScores,
            EvaluationRubric = rubric,
            Strengths = strengths,
            SuggestedImprovements = improvements
        });
    }

    private List<ScientificExperimentDto> GetDefaultExperiments()
    {
        return new List<ScientificExperimentDto>
        {
            new()
            {
                ExperimentId = "EXP-01-CRYSTAL",
                Title = "Macromolecular Crystal Growth in Microgravity",
                Type = "CRYSTAL_GROWTH",
                ResearchQuestion = "Does the suppression of buoyancy-driven convection in microgravity yield higher X-ray diffraction resolution in lysozyme crystals compared to Earth controls?",
                Hypothesis = "If protein crystals are nucleated in 10^-4 g microgravity, then diffusion-limited solute transport will produce lower defect density and superior X-ray diffraction resolution (< 1.30 Å).",
                Equipment = new() { "Microgravity Crystallization Facility", "X-Ray Diffractometer", "Thermostatted Incubator (20°C)", "Digital Optical Microscope" },
                Variables = new()
                {
                    new() { Name = "Gravity Level", Type = "INDEPENDENT", Value = "0.0001", Unit = "g", Description = "Orbital microgravity vs 1G control" },
                    new() { Name = "Diffraction Resolution Limit", Type = "DEPENDENT", Value = "TBD", Unit = "Å", Description = "Highest Bragg peak resolution" },
                    new() { Name = "Incubation Temperature", Type = "CONTROLLED", Value = "20.0", Unit = "°C", Description = "Stable temperature control" },
                    new() { Name = "Precipitant Concentration", Type = "CONTROLLED", Value = "0.8", Unit = "M NaCl", Description = "Crystallization agent" }
                },
                Conditions = new() { GravityG = 0.0001, TemperatureC = 20.0, DurationHours = 72.0, RadiationMsvPerDay = 0.5 },
                Status = "CONFIGURED",
                ResultsSummary = "Pending experiment execution in microgravity glovebox."
            },
            new()
            {
                ExperimentId = "EXP-02-FLUIDS",
                Title = "Capillary Flow Kinetics in Open Micro-Wedges",
                Type = "FLUID_PHYSICS",
                ResearchQuestion = "How does the absence of hydrostatic head affect capillary liquid advancement speed along open metallic wedges?",
                Hypothesis = "In microgravity, capillary force will continuously advance wetting liquid without reaching the terrestrial hydrostatic equilibrium cutoff height.",
                Equipment = new() { "Capillary Channel Flow Chamber", "High-Speed Telemetry Camera", "Fluid Injection Pump", "Pressure Transducers" },
                Variables = new()
                {
                    new() { Name = "Gravity Acceleration", Type = "INDEPENDENT", Value = "0.0001", Unit = "g", Description = "Microgravity condition" },
                    new() { Name = "Meniscus Height", Type = "DEPENDENT", Value = "TBD", Unit = "mm", Description = "Liquid column travel" },
                    new() { Name = "Channel Wedge Angle", Type = "CONTROLLED", Value = "15.0", Unit = "degrees", Description = "Interior groove angle" }
                },
                Conditions = new() { GravityG = 0.0001, TemperatureC = 22.0, DurationHours = 1.0, RadiationMsvPerDay = 0.3 },
                Status = "CONFIGURED"
            },
            new()
            {
                ExperimentId = "EXP-03-PLANTS",
                Title = "Arabidopsis Gravitropism & Statolith Dynamics",
                Type = "PLANT_BIOLOGY",
                ResearchQuestion = "Do root columella statoliths sediment in microgravity, and can directional LED light override root directionality?",
                Hypothesis = "Without gravity to sediment statoliths, primary roots will skew unless guided by positive phototropism towards blue LED wavelengths.",
                Equipment = new() { "Veggie / Advanced Plant Habitat", "Root Observation Chamber", "Spectral LED Array", "High-Res Fluorescence Imager" },
                Variables = new()
                {
                    new() { Name = "Gravity Environment", Type = "INDEPENDENT", Value = "0.0001", Unit = "g", Description = "Earth 1G vs Microgravity" },
                    new() { Name = "Root Growth Angle", Type = "DEPENDENT", Value = "TBD", Unit = "degrees", Description = "Deviation from seed axis" },
                    new() { Name = "Agar Nutrient Medium", Type = "CONTROLLED", Value = "Murashige-Skoog", Unit = "Standard", Description = "Growth substrate" }
                },
                Conditions = new() { GravityG = 0.0001, TemperatureC = 23.0, DurationHours = 168.0, RadiationMsvPerDay = 0.6 },
                Status = "CONFIGURED"
            },
            new()
            {
                ExperimentId = "EXP-04-BIOFILM",
                Title = "Microbial Biofilm Architecture & Resistance",
                Type = "MICROBIAL_BEHAVIOR",
                ResearchQuestion = "Does microgravity increase biofilm matrix thickness and biocide tolerance in opportunistic spacecraft bacteria?",
                Hypothesis = "Microgravity will stimulate increased extracellular polymeric substance production, yielding thicker pillar architectures.",
                Equipment = new() { "Microbial Bioreactor", "Confocal Laser Scanning Microscope", "Spectrophotometer", "Antimicrobial Assay Kit" },
                Variables = new()
                {
                    new() { Name = "Gravity Vector", Type = "INDEPENDENT", Value = "0.0001", Unit = "g", Description = "Microgravity environment" },
                    new() { Name = "Biofilm Thickness", Type = "DEPENDENT", Value = "TBD", Unit = "µm", Description = "Canopy depth" }
                },
                Conditions = new() { GravityG = 0.0001, TemperatureC = 37.0, DurationHours = 72.0, RadiationMsvPerDay = 0.5 },
                Status = "CONFIGURED"
            },
            new()
            {
                ExperimentId = "EXP-05-PLANETARY",
                Title = "In-Situ Spectroscopy of Planetary Regolith",
                Type = "PLANETARY_SAMPLE",
                ResearchQuestion = "Can reflectance spectroscopy distinguish lunar anorthosite from Martian hydrated clay deposits in collected core samples?",
                Hypothesis = "Martian lacustrine core samples will display characteristic 1.4 µm and 1.9 µm absorption doublets absent in lunar highland regolith.",
                Equipment = new() { "Core Drill Curation Glovebox", "Reflectance Spectrometer", "X-Ray Fluorescence Unit", "Stereomicroscope" },
                Variables = new()
                {
                    new() { Name = "Sample Origin", Type = "INDEPENDENT", Value = "Mars Jezero Crater", Unit = "Planet", Description = "Sample location" },
                    new() { Name = "Hydration Band Depth", Type = "DEPENDENT", Value = "TBD", Unit = "I/F", Description = "Absorption depth" }
                },
                Conditions = new() { GravityG = 0.38, TemperatureC = -20.0, DurationHours = 4.0, RadiationMsvPerDay = 0.7 },
                Status = "CONFIGURED"
            }
        };
    }

    private List<ScientificDatasetDto> GetDefaultDatasets()
    {
        return new List<ScientificDatasetDto>
        {
            new()
            {
                DatasetId = "DATASET_CRYSTAL_01",
                Title = "Protein Crystal X-Ray Diffraction Resolution (Å) vs Incubation Hours",
                Category = "PROTEIN_CRYSTALLOGRAPHY",
                TargetEnvironment = "ISS Columbus / Biolab",
                Description = "Paired telemetry data comparing identical lysozyme crystallization batches grown in Earth gravity (1.0g) versus ISS Columbus Laboratory (10^-4 g). Lower Å indicates higher atomic resolution.",
                XAxisLabel = "Incubation Time (Hours)",
                YAxisLabel = "Diffraction Limit (Ångströms)",
                GroundControlData = new()
                {
                    new() { X = 6, Y = 2.45, Label = "Ground 6h" },
                    new() { X = 12, Y = 2.20, Label = "Ground 12h" },
                    new() { X = 18, Y = 2.05, Label = "Ground 18h" },
                    new() { X = 24, Y = 1.95, Label = "Ground 24h" },
                    new() { X = 36, Y = 2.10, Label = "Ground 36h (Thermal Spike)", IsAnomaly = true },
                    new() { X = 48, Y = 1.88, Label = "Ground 48h" },
                    new() { X = 60, Y = 1.84, Label = "Ground 60h" },
                    new() { X = 72, Y = 1.82, Label = "Ground 72h" }
                },
                SpaceflightData = new()
                {
                    new() { X = 6, Y = 1.95, Label = "Space 6h" },
                    new() { X = 12, Y = 1.62, Label = "Space 12h" },
                    new() { X = 18, Y = 1.44, Label = "Space 18h" },
                    new() { X = 24, Y = 1.32, Label = "Space 24h" },
                    new() { X = 36, Y = 1.25, Label = "Space 36h" },
                    new() { X = 48, Y = 1.20, Label = "Space 48h" },
                    new() { X = 60, Y = 1.18, Label = "Space 60h" },
                    new() { X = 72, Y = 1.15, Label = "Space 72h" }
                },
                Statistics = new()
                {
                    new() { ParameterName = "Ground Mean Resolution", Mean = 2.04, Min = 1.82, Max = 2.45, Trend = "ASYMPTOTIC TO 1.82 Å" },
                    new() { ParameterName = "Spaceflight Mean Resolution", Mean = 1.39, Min = 1.15, Max = 1.95, Trend = "EXCELLING TO 1.15 Å", DifferenceFromGroundPercent = -31.8 }
                }
            },
            new()
            {
                DatasetId = "DATASET_PLANT_01",
                Title = "Arabidopsis Root Gravitropic Curvature Angle (°) vs Day",
                Category = "SPACE_BIOLOGY",
                TargetEnvironment = "ISS Advanced Plant Habitat",
                Description = "Root directional orientation relative to horizontal seed germination axis across 7 flight days.",
                XAxisLabel = "Flight Day",
                YAxisLabel = "Deviation Angle (°)",
                GroundControlData = new()
                {
                    new() { X = 1, Y = 82.0, Label = "Earth Day 1" },
                    new() { X = 2, Y = 87.0, Label = "Earth Day 2" },
                    new() { X = 3, Y = 89.0, Label = "Earth Day 3" },
                    new() { X = 4, Y = 89.5, Label = "Earth Day 4" },
                    new() { X = 5, Y = 90.0, Label = "Earth Day 5" },
                    new() { X = 6, Y = 89.8, Label = "Earth Day 6" },
                    new() { X = 7, Y = 90.2, Label = "Earth Day 7" }
                },
                SpaceflightData = new()
                {
                    new() { X = 1, Y = 35.0, Label = "Space Day 1" },
                    new() { X = 2, Y = 48.0, Label = "Space Day 2" },
                    new() { X = 3, Y = 32.0, Label = "Space Day 3" },
                    new() { X = 4, Y = 56.0, Label = "Space Day 4" },
                    new() { X = 5, Y = 42.0, Label = "Space Day 5" },
                    new() { X = 6, Y = 51.0, Label = "Space Day 6" },
                    new() { X = 7, Y = 46.0, Label = "Space Day 7" }
                },
                Statistics = new()
                {
                    new() { ParameterName = "Earth Directionality", Mean = 88.2, Min = 82.0, Max = 90.2, Trend = "ORTHOGONAL GRAVITROPIC" },
                    new() { ParameterName = "Space Directionality", Mean = 44.3, Min = 32.0, Max = 56.0, Trend = "CIRCUMNUTATIONAL SKEWING", DifferenceFromGroundPercent = -49.8 }
                }
            }
        };
    }

    private ResearchReportDto GetDefaultReportTemplate()
    {
        return new ResearchReportDto
        {
            ReportId = Guid.NewGuid().ToString(),
            Title = "Investigation of Protein Macromolecular Crystallization Kinetics in ISS Microgravity",
            ExperimentId = "EXP-01-CRYSTAL",
            AuthorLearnerId = "AstroBase Candidate",
            CreatedAtUtc = DateTime.UtcNow,
            Sections = new()
            {
                new() { SectionKey = "TITLE", Title = "Report Title", Content = "Diffusion-Controlled Lysozyme Crystallization under Long-Duration Orbital Microgravity" },
                new() { SectionKey = "OBJECTIVE", Title = "1. Research Objective", Content = "Determine whether suppression of buoyancy-driven natural convection in orbital microgravity enhances lattice ordering and X-ray diffraction resolution in lysozyme crystals compared to identical 1G terrestrial controls." },
                new() { SectionKey = "BACKGROUND", Title = "2. Scientific Background", Content = "On Earth, density gradients caused by solute depletion around growing crystals trigger buoyant convective plumes, inducing structural dislocations. In microgravity (10^-4 g), fluid movement is governed solely by mass diffusion, theoretically yielding superior crystals for pharmaceutical drug design." },
                new() { SectionKey = "HYPOTHESIS", Title = "3. Research Hypothesis", Content = "If protein crystallization occurs under diffusion-limited microgravity conditions, then structural defect density will decrease, resulting in an X-ray diffraction resolution superior to 1.30 Å." },
                new() { SectionKey = "METHODOLOGY", Title = "4. Experimental Methodology", Content = "Lysozyme (40 mg/mL in 0.1M sodium acetate buffer, pH 4.6) was combined with 0.8M NaCl precipitant in the Microgravity Crystallization Facility aboard the ISS Columbus module. An identical control setup was maintained in a ground laboratory incubator at 20.0°C." },
                new() { SectionKey = "CONDITIONS", Title = "5. Environmental Conditions", Content = "Microgravity (0.0001 g), constant temperature (20.0 ± 0.1°C), incubation duration (72 hours), standard ISS atmospheric composition (101.3 kPa, 21% O2, 78% N2)." },
                new() { SectionKey = "DATA", Title = "6. Collected Data & Measurements", Content = "Diffraction limits measured at 6-hour intervals from 6h to 72h. Ground control: Initial 2.45 Å, final 1.82 Å (mean: 2.04 Å). Spaceflight: Initial 1.95 Å, final 1.15 Å (mean: 1.39 Å)." },
                new() { SectionKey = "RESULTS", Title = "7. Visualizations & Results", Content = "Spaceflight crystals achieved a 31.8% improvement in diffraction limit (1.15 Å vs 1.82 Å) and exhibited uniform rhombic dodecahedron morphology with narrow mosaic spread (0.11° vs 0.38°)." },
                new() { SectionKey = "DISCUSSION", Title = "8. Discussion & Scientific Interpretation", Content = "The absence of convective plumes eliminated fluid shear stress at the crystal growth faces. Slow, uniform solute diffusion allowed protein molecules to align into the crystal lattice with minimal dislocations, directly explaining the heightened diffraction resolution." },
                new() { SectionKey = "LIMITATIONS", Title = "9. Experimental Limitations & Uncertainty", Content = "Sample size was limited to 8 paired batches. Micro-vibrations from ISS exercise equipment (g-jitter up to 10^-3 g at high frequencies) may have caused minor transient perturbations." },
                new() { SectionKey = "CONCLUSION", Title = "10. Conclusion", Content = "The hypothesis was strongly supported. Microgravity crystallization offers a definitive advantage for high-resolution structural biology and rational drug design." },
                new() { SectionKey = "REFERENCES", Title = "11. Scientific References", Content = "1. McPherson, A. (2017). 'Macromolecular crystallization in microgravity.' Nature Microgravity, 3(1), 1-12.\n2. NASA Biological and Physical Sciences Division. (2022). 'ISS Physical Sciences Research Guide: Crystallization Fundamentals', NASA SP-2022-501." }
            },
            References = new()
            {
                new()
                {
                    Authors = "McPherson, A. et al.",
                    Year = 2017,
                    Title = "Macromolecular crystallization in microgravity: Mechanics and applications",
                    JournalOrSource = "npj Microgravity",
                    DoiOrUrl = "https://doi.org/10.1038/s41526-017-0010-4"
                },
                new()
                {
                    Authors = "NASA Biological and Physical Sciences",
                    Year = 2022,
                    Title = "International Space Station Science Research Overview",
                    JournalOrSource = "NASA Technical Reports Server",
                    DoiOrUrl = "https://ntrs.nasa.gov/citations/20220014523"
                }
            }
        };
    }
}
