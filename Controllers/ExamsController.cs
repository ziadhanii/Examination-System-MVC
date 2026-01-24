namespace ExaminationSystem.Controllers;

[Authorize(Roles = Roles.Instructor + "," + Roles.Admin)]
public class ExamsController(ExaminationSystemDbContext context, ILogger<ExamsController> logger)
    : Controller
{
    public IActionResult Index()
    {
        ViewData["Title"] = "Manage Exams";
        return View();
    }

    public IActionResult Create()
    {
        ViewData["Title"] = "Create Exam";
        return View();
    }
}