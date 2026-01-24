namespace ExaminationSystem.Models;

public class Instructor
{
    public int Id { get; set; }

    public decimal Salary { get; set; }

    public User User { get; set; } = null!;
}
