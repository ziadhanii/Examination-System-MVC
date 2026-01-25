namespace ExaminationSystem;

public class ExaminationSystemDbContext
    : IdentityDbContext<User, IdentityRole<int>, int>
{
    public ExaminationSystemDbContext()
    {
    }

    public ExaminationSystemDbContext(DbContextOptions<ExaminationSystemDbContext> options)
        : base(options)
    {
    }

    public DbSet<Choice> Choices { get; set; }
    public DbSet<Course> Courses { get; set; }
    public DbSet<Exam> Exams { get; set; }
    public DbSet<Instructor> Instructors { get; set; }
    public DbSet<QuestionPool> QuestionPools { get; set; }
    public DbSet<Student> Students { get; set; }
    public DbSet<StudentAnswer> StudentAnswers { get; set; }
    public DbSet<StudentCourse> StudentCourses { get; set; }
    public DbSet<Topic> Topics { get; set; }
    public DbSet<Track> Tracks { get; set; }
    public DbSet<CourseTrack> CourseTrack { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity => { entity.Property(u => u.IsActive).HasDefaultValue(true); });

        modelBuilder.Entity<Student>()
            .HasOne(s => s.Track)
            .WithMany(t => t.Students)
            .HasForeignKey(s => s.TrackId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Student>()
            .HasOne(s => s.User)
            .WithOne(u => u.Student)
            .HasForeignKey<Student>(s => s.Id);

        modelBuilder.Entity<Instructor>()
            .HasOne(i => i.User)
            .WithOne(u => u.Instructor)
            .HasForeignKey<Instructor>(i => i.Id);

        modelBuilder.Entity<Exam>(e =>
        {
            e.Property(x => x.StartTime).HasColumnType("datetime2");
            e.Property(x => x.EndTime).HasColumnType("datetime2");
        });

        modelBuilder.Entity<Choice>(e =>
        {
            e.Property(x => x.Label)
                .HasMaxLength(1)
                .IsUnicode(false);
        });

        modelBuilder.Entity<StudentAnswer>()
            .HasKey(x => new { x.StudentId, x.ExamId, x.QuestionId });

        modelBuilder.Entity<StudentCourse>()
            .HasKey(x => new { x.StudentId, x.CourseId, x.IsCorrective });


        modelBuilder.Entity<CourseTrack>()
            .HasKey(ct => new { ct.CourseId, ct.TrackId });
    }
}