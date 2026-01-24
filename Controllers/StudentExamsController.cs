namespace ExaminationSystem.Controllers;

[Authorize(Roles = Roles.Student)]
public class StudentExamsController(
    ExaminationSystemDbContext context,
    UserManager<User> userManager,
    ILogger<StudentExamsController> logger)
    : Controller
{
    public async Task<IActionResult> Available()
    {
        ViewData["Title"] = "Available Exams";

        var user = await userManager.GetUserAsync(User);
        if (user == null)
        {
            return RedirectToAction("Login", "Account");
        }

        // TODO: Implement logic to get available exams for this student
        return View();
    }

    public async Task<IActionResult> Results()
    {
        ViewData["Title"] = "My Exam Results";

        var user = await userManager.GetUserAsync(User);
        if (user == null)
        {
            return RedirectToAction("Login", "Account");
        }

        // TODO: Implement logic to get student's results
        return View();
    }

    public async Task<IActionResult> Take(int id)
    {
        ViewData["Title"] = "Take Exam";

        var user = await userManager.GetUserAsync(User);
        if (user == null)
        {
            return RedirectToAction("Login", "Account");
        }

        // TODO: Implement exam taking logic
        return View();
    }
}