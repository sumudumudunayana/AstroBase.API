namespace AstroBase.API.Models;

public class LessonSection
{
    public Guid LessonSectionId { get; set; } = Guid.NewGuid();
    public Guid LessonId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string SectionType { get; set; } = "concept";
    public int SortOrder { get; set; }

    public Lesson? Lesson { get; set; }
}

