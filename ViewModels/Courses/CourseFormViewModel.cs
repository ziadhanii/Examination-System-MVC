namespace ExaminationSystem.ViewModels.Courses;

public class CourseFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Course name is required")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Course name must be between 2 and 100 characters")]
    [Display(Name = "Course Name")]
    public string Name { get; set; } = null!;
}