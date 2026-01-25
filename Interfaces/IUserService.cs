namespace ExaminationSystem.Interfaces;

public interface IUserService
{
    Task<IEnumerable<UserListViewModel>> GetAllAsync(string? searchTerm, string? roleFilter);
    Task<User?> GetByIdAsync(int id);
    Task<User?> GetWithRelationsAsync(int id);
    Task<IdentityResult> CreateAsync(CreateUserViewModel model);
    Task<IdentityResult> UpdateAsync(int id, EditUserViewModel model);
    Task<IdentityResult> DeleteAsync(int id, int currentUserId);
    Task<IdentityResult> ResetPasswordAsync(int userId, string newPassword);
    Task<bool> ToggleActiveAsync(int id);
    Task<string?> GetUserRoleAsync(User user);
}
