using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SystemManagementSystem.DTO;
using SystemManagementSystem.Features.Identity.Interface;

namespace SystemManagementSystem.Pages.Account;

public class ResetPasswordModel : PageModel
{
    private readonly IAuthService _authService;

    public ResetPasswordModel(IAuthService authService)
    {
        _authService = authService;
    }

    [BindProperty]
    public ResetPasswordRequest Input { get; set; } = new()
    {
        Email = string.Empty,
        Token = string.Empty,
        NewPassword = string.Empty,
        ConfirmPassword = string.Empty
    };

    public void OnGet(string? email = null)
    {
        if (!string.IsNullOrWhiteSpace(email))
        {
            Input.Email = email;
        }
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var result = await _authService.ResetPasswordAsync(
            Input.Email,
            Input.Token,
            Input.NewPassword,
            HttpContext.RequestAborted);
        if (result.Succeeded)
        {
            TempData["StatusMessage"] = "Your password was reset. Sign in with your new password.";
            return RedirectToPage("./Login");
        }

        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }

        return Page();
    }
}
