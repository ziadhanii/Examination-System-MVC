using ExaminationSystem.Interfaces;

namespace ExaminationSystem.Controllers;

[Authorize(Roles = Roles.Admin)]
public class TracksController(ITrackService trackService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
        => View(await trackService.GetAllAsync());

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var track = await trackService.GetByIdAsync(id);
        if (track is null) return NotFound();

        return View(track);
    }

    [HttpGet]
    public IActionResult Create() => View();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Track track)
    {
        if (!ModelState.IsValid) return View(track);

        await trackService.CreateAsync(track);
        this.SetSuccessMessage("Track created successfully");

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var track = await trackService.GetByIdAsync(id);
        if (track is null) return NotFound();

        return View(track);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Track track)
    {
        if (id != track.Id || !ModelState.IsValid)
            return View(track);

        var result = await trackService.UpdateAsync(id, track);
        if (result is null) return NotFound();

        this.SetSuccessMessage("Track updated successfully");
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var track = await trackService.GetByIdAsync(id);
        if (track is null) return NotFound();

        ViewBag.StudentCount = await trackService.GetStudentCountAsync(id);
        return View(track);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var studentCount = await trackService.GetStudentCountAsync(id);
        if (studentCount > 0)
        {
            this.SetErrorMessage("Cannot delete track with enrolled students");
            return RedirectToAction(nameof(Index));
        }

        var success = await trackService.DeleteAsync(id);
        if (!success) return NotFound();

        this.SetSuccessMessage("Track deleted successfully");
        return RedirectToAction(nameof(Index));
    }
}