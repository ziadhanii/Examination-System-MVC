namespace ExaminationSystem.Interfaces;

public interface ITrackService
{
    Task<IEnumerable<Track>> GetAllAsync();
    Task<Track?> GetByIdAsync(int id);
    Task<Track> CreateAsync(Track track);
    Task<Track?> UpdateAsync(int id, Track track);
    Task<bool> DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
    Task<int> GetStudentCountAsync(int id);
}
