namespace ExaminationSystem.Models;

public class CourseTrack
{
    public int CourseId { get; set; }
    public Course Course { get; set; }

    public int TrackId { get; set; }
    public Track Track { get; set; }
}
