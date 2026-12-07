namespace AstroBase.API.Models;

public class PracticalExercise
{
    public Guid PracticalExerciseId { get; set; } = Guid.NewGuid();
    public Guid LessonId { get; set; }
    public int ExerciseNumber { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Scenario { get; set; } = string.Empty;
    public string LearningObjective { get; set; } = string.Empty;
    public string InitialConditions { get; set; } = "{}"; // JSON formatted state
    public string AvailableActions { get; set; } = "[]"; // JSON actions schema
    public string EvaluationCriteria { get; set; } = "{}"; // JSON criteria & thresholds
    public int SortOrder { get; set; }

    public Lesson? Lesson { get; set; }
    public ICollection<PracticalExerciseAttempt> Attempts { get; set; } = new List<PracticalExerciseAttempt>();
}

