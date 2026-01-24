namespace ExaminationSystem.ViewModels.Admin;

public class ResetPasswordViewModel
{
    public int UserId { get; set; }

    [Display(Name = "Email")] public string Email { get; set; } = null!;

    [Display(Name = "Name")] public string FullName { get; set; } = null!;

    [Required(ErrorMessage = "New password is required")]
    [StringLength(100, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 6)]
    [DataType(DataType.Password)]
    [Display(Name = "New Password")]
    public string NewPassword { get; set; } = null!;

    [DataType(DataType.Password)]
    [Display(Name = "Confirm New Password")]
    [Compare("NewPassword", ErrorMessage = "The password and confirmation password do not match.")]
    public string ConfirmPassword { get; set; } = null!;
}