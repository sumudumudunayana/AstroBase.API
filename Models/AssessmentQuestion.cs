namespace AstroBase.API.Models;

public class AssessmentQuestion
{
    public Guid AssessmentQuestionId { get; set; } = Guid.NewGuid();
    public Guid LessonId { get; set; }
    public string QuestionText { get; set; } = string.Empty;
    public string Options { get; set; } = "[]"; // JSON array of options
    public int CorrectAnswer { get; set; } // Index of correct option (0-based)
    public string Explanation { get; set; } = string.Empty;
    public int SortOrder { get; set; }

    public Lesson? Lesson { get; set; }
}

