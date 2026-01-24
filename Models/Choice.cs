namespace ExaminationSystem.Models;

public class Choice
{
    public int Id { get; set; }

    public string Description { get; set; } = null!;

    public string Label { get; set; } = null!;

    public int? QuestionId { get; set; }

    public QuestionPool? Question { get; set; }
}