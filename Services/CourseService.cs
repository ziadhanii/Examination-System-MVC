using ExaminationSystem.Interfaces;

namespace ExaminationSystem.Services;

public class CourseService(
    ExaminationSystemDbContext context,
    IMapper mapper) : ICourseService
{
    public async Task<IEnumerable<CourseViewModel>> GetAllAsync()
    {
        var courses = await context.Courses
            .AsNoTracking()
            .Include(c => c.Topics)
            .Include(c => c.Exams)
            .Include(c => c.Instructors)
            .OrderBy(c => c.Name)
            .ToListAsync();

        return mapper.Map<IEnumerable<CourseViewModel>>(courses);
    }

    public async Task<CourseViewModel?> GetByIdAsync(int id)
    {
        var course = await context.Courses
            .AsNoTracking()
            .Include(c => c.Topics)
            .Include(c => c.Exams)
            .Include(c => c.Instructors)
            .FirstOrDefaultAsync(c => c.Id == id);

        return course is null ? null : mapper.Map<CourseViewModel>(course);
    }

    public async Task<CourseViewModel> CreateAsync(CourseFormViewModel model)
    {
        var course = mapper.Map<Course>(model);
        
        context.Courses.Add(course);
        await context.SaveChangesAsync();

        return mapper.Map<CourseViewModel>(course);
    }

    public async Task<CourseViewModel?> UpdateAsync(int id, CourseFormViewModel model)
    {
        var course = await context.Courses.FindAsync(id);
        if (course is null) return null;

        mapper.Map(model, course);
        await context.SaveChangesAsync();

        return mapper.Map<CourseViewModel>(course);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var course = await context.Courses.FindAsync(id);
        if (course is null) return false;

        context.Courses.Remove(course);
        await context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> ExistsAsync(int id)
        => await context.Courses.AnyAsync(c => c.Id == id);

    public async Task<bool> HasRelatedDataAsync(int id)
    {
        var course = await context.Courses
            .Include(c => c.Topics)
            .Include(c => c.Exams)
            .Include(c => c.QuestionPools)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (course is null) return false;

        return course.Topics.Count > 0 || 
               course.Exams.Count > 0 || 
               course.QuestionPools.Count > 0;
    }
}
