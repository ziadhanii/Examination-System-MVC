namespace ExaminationSystem.Controllers;

[Authorize(Roles = Roles.Admin)]
public class TracksController(ExaminationSystemDbContext context)
    : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
        => View(await context.Tracks.AsNoTracking().ToListAsync());

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        if (id == null)
            return NotFound();

        return View(await context.Tracks.FindAsync(id));
    }

    [HttpGet]
    public IActionResult Create() => View();


    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Track track)
    {
        if (!ModelState.IsValid) return View(track);

        context.Add(track);
        await context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }


    [HttpGet]
    public async Task<IActionResult> Edit(int id)
        => id != null ? View(await context.Tracks.FindAsync(id)) : NotFound();


    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Track track)
    {
        if (id != track.Id || !ModelState.IsValid)
            return View(track);

        context.Update(track);
        await context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();

        var track = await context.Tracks
            .Include(t => t.Students)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (track is null) return NotFound();

        ViewBag.StudentCount = track.Students.Count;

        return View(track);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var track = await context.Tracks.FindAsync(id);
        if (track is null) return NotFound();

        context.Tracks.Remove(track);
        await context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}