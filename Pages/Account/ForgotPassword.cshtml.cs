using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SystemManagementSystem.DTO;
using SystemManagementSystem.Features.Identity.Interface;

namespace SystemManagementSystem.Pages.Account;

public class ForgotPasswordModel : PageModel
{
    private readonly IAuthService _authService;

    public ForgotPasswordModel(IAuthService authService)
    {
        _authService = authService;
    }

    [BindProperty]
    public ForgotPasswordRequest Input { get; set; } = new() { Email = string.Empty };

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var result = await _authService.ForgotPasswordAsync(
            Input.Email,
            HttpContext.RequestAborted);
        if (result.Succeeded)
        {
            return RedirectToPage("./ResetPassword", new { email = Input.Email });
        }

        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }

        return Page();
    }
}
