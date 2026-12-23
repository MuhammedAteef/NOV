using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SystemManagementSystem.DTO;
using SystemManagementSystem.Enums;
using SystemManagementSystem.Features.Identity.Interface;

namespace SystemManagementSystem.Pages.Account;

public class LoginModel : PageModel
{
    private readonly IAuthService _authService;

    public LoginModel(IAuthService authService)
    {
        _authService = authService;
    }

    [BindProperty]
    public LoginRequest Input { get; set; }

    [TempData]
    public string? StatusMessage { get; set; }

    public string? ReturnUrl { get; set; }

    public void OnGet(string? returnUrl = null)
    {
        ReturnUrl = returnUrl ?? Url.Content("~/");
    }

    public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {
        returnUrl ??= Url.Content("~/");

        if (ModelState.IsValid)
        {
            var result = await _authService.LoginAsync(
                new LoginRequest
                {
                    Email = Input.Email,
                    Password = Input.Password,
                    RememberMe = Input.RememberMe
                },
                HttpContext.RequestAborted);

            if (result == AuthLoginStatus.Success)
            {
                return LocalRedirect(returnUrl);
            }

            if (result == AuthLoginStatus.EmailNotVerified)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Please confirm your email before logging in."
                );

                return Page();
            }


            if (result == AuthLoginStatus.LockedOut)
            {
                ModelState.AddModelError(string.Empty, "Your account is locked out. Please try again later.");
                return Page();
            }

            ModelState.AddModelError(
                string.Empty,
                result == AuthLoginStatus.Blocked
                    ? "This account has been blocked."
                    : "Invalid login attempt. Please check your credentials.");
        }

        ReturnUrl = returnUrl;
        return Page();
    }
}
