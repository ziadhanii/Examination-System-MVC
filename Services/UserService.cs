using ExaminationSystem.Interfaces;

namespace ExaminationSystem.Services;

public class UserService(
    UserManager<User> userManager,
    ExaminationSystemDbContext context,
    IMapper mapper) : IUserService
{
    public async Task<IEnumerable<UserListViewModel>> GetAllAsync(string? searchTerm, string? roleFilter)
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

            var viewModel = mapper.Map<UserListViewModel>(u);
            viewModel.Role = role;
            list.Add(viewModel);
        }

        return list;
    }

    public async Task<User?> GetByIdAsync(int id)
        => await userManager.FindByIdAsync(id.ToString());

    public async Task<User?> GetWithRelationsAsync(int id)
        => await userManager.Users
            .Include(u => u.Student)
            .Include(u => u.Instructor)
            .FirstOrDefaultAsync(u => u.Id == id);

    public async Task<IdentityResult> CreateAsync(CreateUserViewModel model)
    {
        if (await userManager.FindByEmailAsync(model.Email) is not null)
            return IdentityResult.Failed(new IdentityError { Description = "Email already exists" });

        var user = mapper.Map<User>(model);
        user.UserName = model.Email;
        user.EmailConfirmed = true;
        user.IsActive = true;

        var result = await userManager.CreateAsync(user, model.Password);
        if (!result.Succeeded) return result;

        await userManager.AddToRoleAsync(user, model.Role);
        await CreateRoleEntityAsync(user.Id, model);

        return result;
    }

    public async Task<IdentityResult> UpdateAsync(int id, EditUserViewModel model)
    {
        var user = await GetWithRelationsAsync(id);
        if (user is null)
            return IdentityResult.Failed(new IdentityError { Description = "User not found" });

        mapper.Map(model, user);
        user.UserName = model.Email;

        var result = await userManager.UpdateAsync(user);
        if (!result.Succeeded) return result;

        await UpdateUserRoleAsync(user, model.Role);
        await UpdateRoleEntityAsync(user, model);

        return result;
    }

    public async Task<IdentityResult> DeleteAsync(int id, int currentUserId)
    {
        if (id == currentUserId)
            return IdentityResult.Failed(new IdentityError { Description = "You cannot delete yourself" });

        var user = await GetWithRelationsAsync(id);
        if (user is null)
            return IdentityResult.Failed(new IdentityError { Description = "User not found" });

        if (user.Student is not null) context.Students.Remove(user.Student);
        if (user.Instructor is not null) context.Instructors.Remove(user.Instructor);

        await context.SaveChangesAsync();
        return await userManager.DeleteAsync(user);
    }

    public async Task<IdentityResult> ResetPasswordAsync(int userId, string newPassword)
    {
        var user = await userManager.FindByIdAsync(userId.ToString());
        if (user is null)
            return IdentityResult.Failed(new IdentityError { Description = "User not found" });

        var token = await userManager.GeneratePasswordResetTokenAsync(user);
        return await userManager.ResetPasswordAsync(user, token, newPassword);
    }

    public async Task<bool> ToggleActiveAsync(int id)
    {
        var user = await userManager.FindByIdAsync(id.ToString());
        if (user is null) return false;

        user.IsActive = !user.IsActive;
        await userManager.UpdateAsync(user);
        return true;
    }

    public async Task<string?> GetUserRoleAsync(User user)
        => (await userManager.GetRolesAsync(user)).FirstOrDefault();

    private async Task CreateRoleEntityAsync(int userId, CreateUserViewModel model)
    {
        switch (model.Role)
        {
            case Roles.Student:
                context.Students.Add(new Student
                {
                    Id = userId,
                    IntakeNumber = model.IntakeNumber!.Value,
                    TrackId = model.TrackId!.Value
                });
                break;
            case Roles.Instructor:
                context.Instructors.Add(new Instructor
                {
                    Id = userId,
                    Salary = model.Salary!.Value
                });
                break;
        }

        await context.SaveChangesAsync();
    }

    private async Task UpdateRoleEntityAsync(User user, EditUserViewModel model)
    {
        if (model.Role == Roles.Student)
        {
            user.Student ??= new Student { Id = user.Id };
            user.Student.IntakeNumber = model.IntakeNumber!.Value;
            user.Student.TrackId = model.TrackId!.Value;
        }
        else if (model.Role == Roles.Instructor)
        {
            user.Instructor ??= new Instructor { Id = user.Id };
            user.Instructor.Salary = model.Salary!.Value;
        }

        await context.SaveChangesAsync();
    }

    private async Task UpdateUserRoleAsync(User user, string role)
    {
        var roles = await userManager.GetRolesAsync(user);
        await userManager.RemoveFromRolesAsync(user, roles);
        await userManager.AddToRoleAsync(user, role);
    }
}
