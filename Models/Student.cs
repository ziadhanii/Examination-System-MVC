namespace ExaminationSystem.Models;

public class Student
{
    public int Id { get; set; }

    public int IntakeNumber { get; set; }

    public int TrackId { get; set; }
    public Track Track { get; set; }

    public User User { get; set; } = null!;
}
