namespace AstroBase.API.Models;

public class Lesson
{
    public Guid LessonId { get; set; } = Guid.NewGuid();
    public Guid TrainingModuleId { get; set; }
    public int LessonNumber { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public int EstimatedDurationMinutes { get; set; }
    public int SortOrder { get; set; }
    public bool IsPublished { get; set; } = true;

    public TrainingModule? TrainingModule { get; set; }
    public ICollection<LessonSection> Sections { get; set; } = new List<LessonSection>();
    public ICollection<AssessmentQuestion> QuizQuestions { get; set; } = new List<AssessmentQuestion>();
    public ICollection<LessonProgress> ProgressRecords { get; set; } = new List<LessonProgress>();
    public ICollection<AssessmentAttempt> AssessmentAttempts { get; set; } = new List<AssessmentAttempt>();
    public ICollection<PracticalExercise> PracticalExercises { get; set; } = new List<PracticalExercise>();
}

