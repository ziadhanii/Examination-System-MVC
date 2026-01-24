namespace ExaminationSystem.Controllers;

[Authorize(Roles = Roles.Instructor + "," + Roles.Admin)]
public class QuestionsController(ExaminationSystemDbContext context, ILogger<QuestionsController> logger)
    : Controller
{
    public IActionResult Index()
    {
        ViewData["Title"] = "Question Bank";
        return View();
    }
}