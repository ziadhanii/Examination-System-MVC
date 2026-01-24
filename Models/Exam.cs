namespace ExaminationSystem.Models;

public class Exam
{
    public int Id { get; set; }

    public int? MinGrade { get; set; }

    public int? MaxGrade { get; set; }

    public DateTime StartTime { get; set; }

    public DateTime EndTime { get; set; }

    public int? CourseId { get; set; }

    public Course? Course { get; set; }

    public ICollection<StudentAnswer> StudentAnswers { get; set; } = [];

    public ICollection<QuestionPool> Questions { get; set; } = [];
}