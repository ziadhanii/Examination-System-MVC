namespace ExaminationSystem.Interfaces;

public interface ITopicService
{
    Task<IEnumerable<TopicViewModel>> GetAllAsync();
    Task<TopicViewModel?> GetByIdAsync(int id);
    Task<TopicFormViewModel?> GetForEditAsync(int id);
    Task<TopicViewModel> CreateAsync(TopicFormViewModel model);
    Task<TopicViewModel?> UpdateAsync(int id, TopicFormViewModel model);
    Task<bool> DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
    Task<IEnumerable<SelectListItem>> GetCourseSelectListAsync(int? selectedCourseId = null);
}