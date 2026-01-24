namespace ExaminationSystem.Models;

public class StudentCourse
{
    public bool IsCorrective { get; set; }

    public int Grade { get; set; }

    public int CourseId { get; set; }
    public Course Course { get; set; } = null!;

    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;
}
