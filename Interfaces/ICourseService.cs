namespace ExaminationSystem.Interfaces;

public interface ICourseService
{
    Task<IEnumerable<CourseViewModel>> GetAllAsync();
    Task<CourseViewModel?> GetByIdAsync(int id);
    Task<CourseViewModel> CreateAsync(CourseFormViewModel model);
    Task<CourseViewModel?> UpdateAsync(int id, CourseFormViewModel model);
    Task<bool> DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
    Task<bool> HasRelatedDataAsync(int id);
}
