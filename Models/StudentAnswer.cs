namespace ExaminationSystem.Models;

public class StudentAnswer
{
    public int StudentId { get; set; }

    public int ExamId { get; set; }

    public int QuestionId { get; set; }

    public string Choice { get; set; } = null!;

    public int? Grade { get; set; }

    public Exam Exam { get; set; } = null!;

    public QuestionPool Question { get; set; } = null!;

    public Student Student { get; set; } = null!;
}
