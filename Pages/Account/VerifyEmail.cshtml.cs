using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using SystemManagementSystem.Features.Identity.Interface;

namespace SystemManagementSystem.Pages.Account;

public class VerifyEmailModel : PageModel
{
    private readonly IAuthService _authService;

    public VerifyEmailModel(IAuthService authService)
    {
        _authService = authService;
    }

    [BindProperty(SupportsGet = true)]
    public string Email { get; set; } = string.Empty;

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public class InputModel
    {
        [Required]
        [StringLength(6, MinimumLength = 6)]
        public string Code { get; set; } = string.Empty;
    }

    public async Task<IActionResult> OnPostVerifyAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var result = await _authService.VerifyEmailAsync(Email, Input.Code, HttpContext.RequestAborted);

        if (result.Succeeded)
        {
            return RedirectToPage("/Account/Login");
        }
        else
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return Page();
        }
    }

    public async Task<IActionResult> OnPostResendCodeAsync()
    {
        if (string.IsNullOrWhiteSpace(Email))
        {
            ModelState.AddModelError(string.Empty, "Email is required.");
            return Page();
        }

        var result = await _authService.ResendVerificationCodeAsync(Email, HttpContext.RequestAborted);

        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return Page();
        }

        return Page();
    }
}