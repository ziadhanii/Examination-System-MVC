namespace ExaminationSystem.ViewModels.Admin;

public class EditUserViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "First name is required")]
    [StringLength(50, ErrorMessage = "First name cannot exceed 50 characters")]
    [Display(Name = "First Name")]
    public string FirstName { get; set; } = null!;

    [Required(ErrorMessage = "Last name is required")]
    [StringLength(50, ErrorMessage = "Last name cannot exceed 50 characters")]
    [Display(Name = "Last Name")]
    public string LastName { get; set; } = null!;

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email address")]
    [Display(Name = "Email")]
    public string Email { get; set; } = null!;

    [Display(Name = "Active")] public bool IsActive { get; set; }

    [Required(ErrorMessage = "Role is required")]
    [Display(Name = "Role")]
    public string Role { get; set; } = null!;

    public string? CurrentRole { get; set; }

    // Student-specific fields
    [Display(Name = "Intake Number")] public int? IntakeNumber { get; set; }

    [Display(Name = "Track")] public int? TrackId { get; set; }

    // Instructor-specific fields
    [Display(Name = "Salary")]
    [DataType(DataType.Currency)]
    [Range(0, double.MaxValue, ErrorMessage = "Salary must be a positive number")]
    public decimal? Salary { get; set; }
}