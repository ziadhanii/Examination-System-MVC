namespace ExaminationSystem.Extensions;

public static class ControllerExtensions
{
    public static void SetSuccessMessage(this Controller controller, string message)
        => controller.TempData["SuccessMessage"] = message;

    public static void SetErrorMessage(this Controller controller, string message)
        => controller.TempData["ErrorMessage"] = message;

    public static void SetWarningMessage(this Controller controller, string message)
        => controller.TempData["WarningMessage"] = message;

    public static void AddIdentityErrors(this Controller controller, IdentityResult result)
    {
        foreach (var error in result.Errors)
            controller.ModelState.AddModelError(string.Empty, error.Description);
    }
}
