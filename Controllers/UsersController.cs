using ExaminationSystem.Interfaces;

namespace ExaminationSystem.Controllers;

[Authorize(Roles = Roles.Admin)]
public class UsersController(
    IUserService userService,
    ITrackService trackService,
    ILogger<UsersController> logger)
    : Controller
{
    public async Task<IActionResult> Index(string? searchTerm, string? roleFilter)
    {
        var users = await userService.GetAllAsync(searchTerm, roleFilter);

        ViewBag.SearchTerm = searchTerm;
        ViewBag.RoleFilter = roleFilter;
        ViewBag.Roles = new SelectList(Roles.All);

        return View(users);
    }

    public async Task<IActionResult> Details(int id)
    {
        var user = await userService.GetWithRelationsAsync(id);
        if (user is null) return NotFound();

        ViewBag.Role = await userService.GetUserRoleAsync(user);
        return View(user);
    }

    public async Task<IActionResult> Create()
    {
        await PopulateDropdowns();
        return View(new CreateUserViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateUserViewModel model)
    {
        ValidateRoleData(model);

        if (!ModelState.IsValid)
            return await ReturnView(model);

        var result = await userService.CreateAsync(model);
        if (!result.Succeeded)
        {
            this.AddIdentityErrors(result);
            return await ReturnView(model);
        }

        this.SetSuccessMessage("User created successfully");
        logger.LogInformation("User {Email} created", model.Email);

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var user = await userService.GetWithRelationsAsync(id);
        if (user is null) return NotFound();

        var role = await userService.GetUserRoleAsync(user) ?? "";

        var model = new EditUserViewModel
        {
            Id = user.Id,
            Email = user.Email!,
            FirstName = user.FirstName,
            LastName = user.LastName,
            IsActive = user.IsActive,
            Role = role,
            CurrentRole = role,
            IntakeNumber = user.Student?.IntakeNumber,
            TrackId = user.Student?.TrackId,
            Salary = user.Instructor?.Salary
        };

        await PopulateDropdowns();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, EditUserViewModel model)
    {
        if (id != model.Id) return NotFound();

        ValidateRoleData(model);

        if (!ModelState.IsValid)
            return await ReturnView(model);

        var result = await userService.UpdateAsync(id, model);
        if (!result.Succeeded)
        {
            this.AddIdentityErrors(result);
            return await ReturnView(model);
        }

        this.SetSuccessMessage("User updated successfully");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var currentUserId = User.GetUserId();
        var result = await userService.DeleteAsync(id, currentUserId);

        if (!result.Succeeded)
        {
            this.SetErrorMessage(result.Errors.FirstOrDefault()?.Description ?? "Delete failed");
            return RedirectToAction(nameof(Index));
        }

        this.SetSuccessMessage("User deleted successfully");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
    {
        var result = await userService.ResetPasswordAsync(model.UserId, model.NewPassword);

        if (!result.Succeeded)
        {
            this.AddIdentityErrors(result);
            return View(model);
        }

        this.SetSuccessMessage("Password reset successfully");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> ToggleActive(int id)
    {
        var success = await userService.ToggleActiveAsync(id);
        if (!success) return NotFound();

        return RedirectToAction(nameof(Index));
    }

    private void ValidateRoleData(CreateUserViewModel m)
    {
        switch (m.Role)
        {
            case Roles.Student:
                if (!m.IntakeNumber.HasValue)
                    ModelState.AddModelError("IntakeNumber", "Required");
                if (!m.TrackId.HasValue)
                    ModelState.AddModelError("TrackId", "Required");
                break;
            case Roles.Instructor when !m.Salary.HasValue:
                ModelState.AddModelError("Salary", "Required");
                break;
        }
    }

    private void ValidateRoleData(EditUserViewModel m)
    {
        switch (m.Role)
        {
            case Roles.Student:
                if (!m.IntakeNumber.HasValue)
                    ModelState.AddModelError("IntakeNumber", "Required");
                if (!m.TrackId.HasValue)
                    ModelState.AddModelError("TrackId", "Required");
                break;
            case Roles.Instructor when !m.Salary.HasValue:
                ModelState.AddModelError("Salary", "Required");
                break;
        }
    }

    private async Task PopulateDropdowns()
    {
        ViewBag.Roles = new SelectList(new[] { Roles.Student, Roles.Instructor });
        ViewBag.Tracks = new SelectList(await trackService.GetAllAsync(), "Id", "Name");
    }

    private async Task<IActionResult> ReturnView(object model)
    {
        await PopulateDropdowns();
        return View(model);
    }
}