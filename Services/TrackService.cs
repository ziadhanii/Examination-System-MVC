using ExaminationSystem.Interfaces;

namespace ExaminationSystem.Services;

public class TrackService(ExaminationSystemDbContext context) : ITrackService
{
    public async Task<IEnumerable<Track>> GetAllAsync()
        => await context.Tracks.AsNoTracking().OrderBy(t => t.Name).ToListAsync();

    public async Task<Track?> GetByIdAsync(int id)
        => await context.Tracks.FindAsync(id);

    public async Task<Track> CreateAsync(Track track)
    {
        context.Tracks.Add(track);
        await context.SaveChangesAsync();
        return track;
    }

    public async Task<Track?> UpdateAsync(int id, Track track)
    {
        var existing = await context.Tracks.FindAsync(id);
        if (existing is null) return null;

        existing.Name = track.Name;
        await context.SaveChangesAsync();

        return existing;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var track = await context.Tracks.FindAsync(id);
        if (track is null) return false;

        context.Tracks.Remove(track);
        await context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> ExistsAsync(int id)
        => await context.Tracks.AnyAsync(t => t.Id == id);

    public async Task<int> GetStudentCountAsync(int id)
    {
        var track = await context.Tracks
            .Include(t => t.Students)
            .FirstOrDefaultAsync(t => t.Id == id);

        return track?.Students.Count ?? 0;
    }
}
