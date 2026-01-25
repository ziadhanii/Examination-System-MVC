namespace ExaminationSystem.ViewModels.Topics;

public class TopicFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Topic name is required")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Topic name must be between 2 and 100 characters")]
    [Display(Name = "Topic Name")]
    public string Name { get; set; } = null!;

    [Display(Name = "Course")] public int? CourseId { get; set; }

    public IEnumerable<SelectListItem> Courses { get; set; } = [];
}