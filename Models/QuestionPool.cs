namespace ExaminationSystem.Models;

public class QuestionPool
{
    public int Id { get; set; }

    public string Description { get; set; } = null!;

    public string Type { get; set; } = null!;

    public string CorrectChoice { get; set; } = null!;

    public int Grade { get; set; }

    public int? CourseId { get; set; }
    public virtual Course? Course { get; set; }


    public virtual ICollection<Choice> Choices { get; set; } = [];
    public virtual ICollection<StudentAnswer> StudentAnswers { get; set; } = [];

    public virtual ICollection<Exam> Exams { get; set; } = [];
}
