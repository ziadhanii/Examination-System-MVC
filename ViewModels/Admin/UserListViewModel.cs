namespace ExaminationSystem.ViewModels.Admin;

public class UserListViewModel
{
    public int Id { get; set; }
    public string Email { get; set; } = null!;
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string FullName => $"{FirstName} {LastName}";
    public string Role { get; set; } = null!;
    public bool IsActive { get; set; }
    public DateTime? LastLoginDate { get; set; }
}