namespace ExaminationSystem.Controllers;

public class TopicsController(ITopicService topicService) : Controller
{
    public async Task<IActionResult> Index(int? editId = null)
    {
        var viewModel = new TopicIndexViewModel
        {
            Topics = await topicService.GetAllAsync(),
            FormModel = new TopicFormViewModel()
        };

        viewModel.FormModel.Courses =
            await topicService.GetCourseSelectListAsync();

        if (editId.HasValue)
        {
            var editModel = await topicService.GetForEditAsync(editId.Value);

            if (editModel != null)
            {
                viewModel.FormModel = editModel;
                viewModel.FormModel.Courses =
                    await topicService.GetCourseSelectListAsync(editModel.CourseId);
            }
        }

        return View(viewModel);
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TopicIndexViewModel vm)
    {
        var model = vm.FormModel;

        if (!ModelState.IsValid)
            return await ReloadView(model);

        await topicService.CreateAsync(model);

        TempData["Success"] = "Topic created successfully.";
        return RedirectToAction(nameof(Index));
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(TopicIndexViewModel vm)
    {
        var model = vm.FormModel;

        if (!ModelState.IsValid)
            return await ReloadView(model);

        await topicService.UpdateAsync(model.Id, model);

        TempData["Success"] = "Topic updated successfully.";
        return RedirectToAction(nameof(Index));
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await topicService.DeleteAsync(id);

        TempData[deleted ? "Success" : "Error"] =
            deleted ? "Topic deleted successfully." : "Topic not found.";

        return RedirectToAction(nameof(Index));
    }


    private async Task<IActionResult> ReloadView(TopicFormViewModel model)
    {
        var vm = new TopicIndexViewModel
        {
            Topics = await topicService.GetAllAsync(),
            FormModel = model
        };

        vm.FormModel.Courses =
            await topicService.GetCourseSelectListAsync(model.CourseId);

        return View(nameof(Index), vm);
    }
}