using ExaminationSystem.Interfaces;

namespace ExaminationSystem.Controllers;

[Authorize(Roles = Roles.Admin)]
public class CoursesController(ICourseService courseService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(string? searchTerm, int? editId)
    {
        var courses = await courseService.GetAllAsync();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            courses = courses.Where(c =>
                c.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase));
        }

        var viewModel = new CourseIndexViewModel
        {
            Courses = courses,
            SearchTerm = searchTerm,
            EditingCourseId = editId
        };

        if (editId.HasValue)
        {
            var course = await courseService.GetByIdAsync(editId.Value);
            if (course is not null)
            {
                viewModel.FormModel = new CourseFormViewModel
                {
                    Id = course.Id,
                    Name = course.Name
                };
            }
        }

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CourseIndexViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.Courses = await courseService.GetAllAsync();
            return View(nameof(Index), model);
        }

        await courseService.CreateAsync(model.FormModel);
        TempData["SuccessMessage"] = "Course created successfully";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(CourseIndexViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.Courses = await courseService.GetAllAsync();
            model.EditingCourseId = model.FormModel.Id;
            return View(nameof(Index), model);
        }

        var result = await courseService.UpdateAsync(model.FormModel.Id, model.FormModel);
        if (result is null)
        {
            TempData["ErrorMessage"] = "Course not found";
            return RedirectToAction(nameof(Index));
        }

        TempData["SuccessMessage"] = "Course updated successfully";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var hasRelatedData = await courseService.HasRelatedDataAsync(id);
        if (hasRelatedData)
        {
            TempData["ErrorMessage"] = "Cannot delete course with related data (topics, exams, or questions)";
            return RedirectToAction(nameof(Index));
        }

        var success = await courseService.DeleteAsync(id);
        TempData[success ? "SuccessMessage" : "ErrorMessage"] =
            success ? "Course deleted successfully" : "Course not found";

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> GetCourse(int id)
    {
        var course = await courseService.GetByIdAsync(id);
        if (course is null)
            return NotFound();

        return Json(new { course.Id, course.Name });
    }
}