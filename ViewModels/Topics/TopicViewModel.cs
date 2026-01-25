namespace ExaminationSystem.ViewModels.Topics;

public class TopicViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public int? CourseId { get; set; }
    public string? CourseName { get; set; }
}