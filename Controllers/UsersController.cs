namespace ExaminationSystem.Controllers;

[Authorize(Roles = Roles.Admin)]
public class UsersController(
    UserManager<User> userManager,
    ExaminationSystemDbContext context,
    ILogger<UsersController> logger)
    : Controller
{
    public async Task<IActionResult> Index(string? searchTerm, string? roleFilter)
    {
        var users = await userManager.Users
            .Where(u =>
                string.IsNullOrEmpty(searchTerm) ||
                u.Email!.Contains(searchTerm) ||
                u.FirstName.Contains(searchTerm) ||
                u.LastName.Contains(searchTerm))
            .OrderBy(u => u.LastName)
            .ThenBy(u => u.FirstName)
            .ToListAsync();

        var list = new List<UserListViewModel>();

        foreach (var u in users)
        {
            var role = (await userManager.GetRolesAsync(u)).FirstOrDefault() ?? "No Role";

            if (!string.IsNullOrEmpty(roleFilter) && role != roleFilter)
                continue;

            list.Add(new UserListViewModel
            {
                Id = u.Id,
                Email = u.Email!,
                FirstName = u.FirstName,
                LastName = u.LastName,
                Role = role,
                IsActive = u.IsActive
            });
        }

        ViewBag.SearchTerm = searchTerm;
        ViewBag.RoleFilter = roleFilter;
        ViewBag.Roles = new SelectList(Roles.All);

        return View(list);
    }

    public async Task<IActionResult> Details(int id)
    {
        var user = await GetUserWithRelations(id);
        if (user == null) return NotFound();

        ViewBag.Role = (await userManager.GetRolesAsync(user)).FirstOrDefault();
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

        if (await userManager.FindByEmailAsync(model.Email) != null)
            return await ReturnError(model, "Email", "Email already exists");

        var user = MapUser(model);

        var result = await userManager.CreateAsync(user, model.Password);
        if (!result.Succeeded)
            return await ReturnIdentityErrors(model, result);

        await userManager.AddToRoleAsync(user, model.Role);
        await CreateRoleEntityAsync(user.Id, model);

        TempData["SuccessMessage"] = "User created successfully";
        logger.LogInformation("User {Email} created", model.Email);

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var user = await GetUserWithRelations(id);
        if (user == null) return NotFound();

        var role = (await userManager.GetRolesAsync(user)).FirstOrDefault() ?? "";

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

        var user = await GetUserWithRelations(id);
        if (user == null) return NotFound();

        UpdateUser(user, model);

        var result = await userManager.UpdateAsync(user);
        if (!result.Succeeded)
            return await ReturnIdentityErrors(model, result);

        await UpdateUserRoleAsync(user, model.Role);
        await UpdateRoleEntityAsync(user, model);

        TempData["SuccessMessage"] = "User updated successfully";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var user = await GetUserWithRelations(id);
        if (user == null) return NotFound();

        if ((await userManager.GetUserAsync(User))?.Id == id)
        {
            TempData["ErrorMessage"] = "You cannot delete yourself.";
            return RedirectToAction(nameof(Index));
        }

        if (user.Student != null) context.Students.Remove(user.Student);
        if (user.Instructor != null) context.Instructors.Remove(user.Instructor);

        await context.SaveChangesAsync();
        await userManager.DeleteAsync(user);

        TempData["SuccessMessage"] = "User deleted successfully";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
    {
        var user = await userManager.FindByIdAsync(model.UserId.ToString());
        if (user == null) return NotFound();

        var token = await userManager.GeneratePasswordResetTokenAsync(user);
        var result = await userManager.ResetPasswordAsync(user, token, model.NewPassword);

        if (!result.Succeeded)
            return await ReturnIdentityErrors(model, result);

        TempData["SuccessMessage"] = "Password reset successfully";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> ToggleActive(int id)
    {
        var user = await userManager.FindByIdAsync(id.ToString());
        if (user == null) return NotFound();

        user.IsActive = !user.IsActive;
        await userManager.UpdateAsync(user);

        return RedirectToAction(nameof(Index));
    }

    private async Task<User?> GetUserWithRelations(int id) =>
        await userManager.Users
            .Include(u => u.Student)
            .Include(u => u.Instructor)
            .FirstOrDefaultAsync(u => u.Id == id);

    private static User MapUser(CreateUserViewModel m) => new()
    {
        UserName = m.Email,
        Email = m.Email,
        FirstName = m.FirstName,
        LastName = m.LastName,
        EmailConfirmed = true,
        IsActive = true
    };

    private static void UpdateUser(User u, EditUserViewModel m)
    {
        u.FirstName = m.FirstName;
        u.LastName = m.LastName;
        u.Email = m.Email;
        u.UserName = m.Email;
        u.IsActive = m.IsActive;
    }

    private void ValidateRoleData(CreateUserViewModel m)
    {
        switch (m.Role)
        {
            case Roles.Student:
            {
                if (!m.IntakeNumber.HasValue)
                    ModelState.AddModelError("IntakeNumber", "Required");

                if (!m.TrackId.HasValue)
                    ModelState.AddModelError("TrackId", "Required");
                break;
            }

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
            {
                if (!m.IntakeNumber.HasValue)
                    ModelState.AddModelError("IntakeNumber", "Required");

                if (!m.TrackId.HasValue)
                    ModelState.AddModelError("TrackId", "Required");
                break;
            }
            case Roles.Instructor when !m.Salary.HasValue:
                ModelState.AddModelError("Salary", "Required");
                break;
        }
    }

    private async Task CreateRoleEntityAsync(int userId, CreateUserViewModel m)
    {
        switch (m.Role)
        {
            case Roles.Student:
                context.Students.Add(new Student
                    { Id = userId, IntakeNumber = m.IntakeNumber!.Value, TrackId = m.TrackId!.Value });
                break;
            case Roles.Instructor:
                context.Instructors.Add(new Instructor { Id = userId, Salary = m.Salary!.Value });
                break;
        }

        await context.SaveChangesAsync();
    }

    private async Task UpdateRoleEntityAsync(User user, EditUserViewModel m)
    {
        if (m.Role == Roles.Student)
        {
            user.Student ??= new Student { Id = user.Id };

            user.Student.IntakeNumber = m.IntakeNumber!.Value;
            user.Student.TrackId = m.TrackId!.Value;
        }
        else
        {
            user.Instructor ??= new Instructor { Id = user.Id };
            user.Instructor.Salary = m.Salary!.Value;
        }

        await context.SaveChangesAsync();
    }

    private async Task UpdateUserRoleAsync(User user, string role)
    {
        var roles = await userManager.GetRolesAsync(user);
        await userManager.RemoveFromRolesAsync(user, roles);
        await userManager.AddToRoleAsync(user, role);
    }

    private async Task PopulateDropdowns()
    {
        ViewBag.Roles = new SelectList(new[] { Roles.Student, Roles.Instructor });
        ViewBag.Tracks = new SelectList(await context.Tracks.ToListAsync(), "Id", "Name");
    }

    private async Task<IActionResult> ReturnView(object model)
    {
        await PopulateDropdowns();
        return View(model);
    }

    private async Task<IActionResult> ReturnError(object model, string key, string msg)
    {
        ModelState.AddModelError(key, msg);
        await PopulateDropdowns();
        return View(model);
    }

    private async Task<IActionResult> ReturnIdentityErrors(object model, IdentityResult result)
    {
        foreach (var e in result.Errors)
            ModelState.AddModelError("", e.Description);

        await PopulateDropdowns();
        return View(model);
    }
}