namespace AstroBase.API.Models;

public class TrainingModule
{
    public Guid TrainingModuleId { get; set; } = Guid.NewGuid();
    public Guid CourseId { get; set; }
    public int ModuleNumber { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Difficulty { get; set; } = "Beginner";
    public int EstimatedDurationMinutes { get; set; }
    public bool IsPublished { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Course? Course { get; set; }
    public ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();
}

