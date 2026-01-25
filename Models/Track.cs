namespace ExaminationSystem.Models;

public class Track
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    public ICollection<Student> Students { get; set; } = [];

    public ICollection<CourseTrack> CourseTracks { get; set; }
}
