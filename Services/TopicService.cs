using ExaminationSystem.Interfaces;
using ExaminationSystem.ViewModels.Topics;

namespace ExaminationSystem.Services;

public class TopicService(
    ExaminationSystemDbContext context,
    IMapper mapper) : ITopicService
{
    public async Task<IEnumerable<TopicViewModel>> GetAllAsync()
    {
        var topics = await context.Topics
            .AsNoTracking()
            .Include(t => t.Course)
            .OrderBy(t => t.Name)
            .ToListAsync();

        return mapper.Map<IEnumerable<TopicViewModel>>(topics);
    }

    public async Task<TopicViewModel?> GetByIdAsync(int id)
    {
        var topic = await context.Topics
            .AsNoTracking()
            .Include(t => t.Course)
            .FirstOrDefaultAsync(t => t.Id == id);

        return topic is null ? null : mapper.Map<TopicViewModel>(topic);
    }

    public async Task<TopicFormViewModel?> GetForEditAsync(int id)
    {
        var topic = await context.Topics
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id);

        if (topic is null) return null;

        var model = mapper.Map<TopicFormViewModel>(topic);
        model.Courses = await GetCourseSelectListAsync(topic.CourseId);

        return model;
    }

    public async Task<TopicViewModel> CreateAsync(TopicFormViewModel model)
    {
        var topic = mapper.Map<Topic>(model);

        context.Topics.Add(topic);
        await context.SaveChangesAsync();

        // Reload with course for proper mapping
        await context.Entry(topic)
            .Reference(t => t.Course)
            .LoadAsync();

        return mapper.Map<TopicViewModel>(topic);
    }

    public async Task<TopicViewModel?> UpdateAsync(int id, TopicFormViewModel model)
    {
        var topic = await context.Topics.FindAsync(id);
        if (topic is null) return null;

        mapper.Map(model, topic);
        await context.SaveChangesAsync();

        // Reload with course for proper mapping
        await context.Entry(topic)
            .Reference(t => t.Course)
            .LoadAsync();

        return mapper.Map<TopicViewModel>(topic);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var topic = await context.Topics.FindAsync(id);
        if (topic is null) return false;

        context.Topics.Remove(topic);
        await context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> ExistsAsync(int id)
        => await context.Topics.AnyAsync(t => t.Id == id);

    public async Task<IEnumerable<SelectListItem>> GetCourseSelectListAsync(int? selectedCourseId = null)
    {
        var courses = await context.Courses
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.Name,
                Selected = c.Id == selectedCourseId
            })
            .ToListAsync();

        return courses;
    }
}
