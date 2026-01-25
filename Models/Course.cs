namespace ExaminationSystem.Models;

public class Course
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public ICollection<Exam> Exams { get; set; } = [];

    public ICollection<QuestionPool> QuestionPools { get; set; } = [];

    public ICollection<StudentCourse> StudentCourses { get; set; } = [];

    public ICollection<Topic> Topics { get; set; } = [];

    public ICollection<Instructor> Instructors { get; set; } = [];

    public ICollection<CourseTrack> CourseTracks { get; set; }

}