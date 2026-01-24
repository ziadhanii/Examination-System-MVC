namespace ExaminationSystem.Models;

public class User : IdentityUser<int>
{
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public bool IsActive { get; set; } = true;

    public string FullName => $"{FirstName} {LastName}";

    public Student? Student { get; set; }
    public Instructor? Instructor { get; set; }
}