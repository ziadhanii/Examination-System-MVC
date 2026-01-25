namespace ExaminationSystem.ViewModels.Courses;

public class CourseViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public int TopicsCount { get; set; }
    public int ExamsCount { get; set; }
    public int InstructorsCount { get; set; }
    public bool CanDelete { get; set; }
}