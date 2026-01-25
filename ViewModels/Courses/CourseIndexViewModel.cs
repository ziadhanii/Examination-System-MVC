namespace ExaminationSystem.ViewModels.Courses;

public class CourseIndexViewModel
{
    public IEnumerable<CourseViewModel> Courses { get; set; } = [];
    public CourseFormViewModel FormModel { get; set; } = new();
    public int? EditingCourseId { get; set; }
    public string? SearchTerm { get; set; }
}