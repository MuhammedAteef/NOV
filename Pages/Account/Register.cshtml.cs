using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SystemManagementSystem.Enums;
using SystemManagementSystem.DTO;
using SystemManagementSystem.Features.Identity.Interface;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace SystemManagementSystem.Pages.Account;

public class RegisterModel : PageModel
{
    private readonly IAuthService _authService;

    public RegisterModel(IAuthService authService)
    {
        _authService = authService;
    }

    [BindProperty]
    public RegisterAccountRequest Input { get; set; }

    [BindProperty]
    public IFormFile? ProfileImage { get; set; }

    public string? ReturnUrl { get; set; }

    public IReadOnlyList<SelectListItem> AvailableRoles { get; } =
    [
        new SelectListItem("Sales Operator", nameof(UserRole.SalesOperator)),
        new SelectListItem("Purchasing Manager", nameof(UserRole.PurchasingManager))
    ];

    public void OnGet(string? returnUrl = null)
    {
        ReturnUrl = returnUrl;
    }

    public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {
        returnUrl ??= Url.Content("/VerifyEmail");

        if (ModelState.IsValid)
        {
            var result = await _authService.RegisterUserAsync(new RegisterAccountRequest
            {
                UserName = Input.UserName,
                Phone = Input.Phone,
                Email = Input.Email,
                Address = Input.Address,
                Password = Input.Password,
                Role = Input.Role
            }, ProfileImage, HttpContext.RequestAborted);

            if (result.Succeeded)
            {
                return RedirectToPage("/Account/VerifyEmail", new { email = Input.Email });
            }

            foreach (var error in result.Errors)
            {
                var key = error.Code switch
                {
                    "DuplicateEmail" => $"{nameof(Input)}.{nameof(Input.Email)}",
                    "ProfileImage" => nameof(ProfileImage),
                    _ => string.Empty
                };
                ModelState.AddModelError(key, error.Description);
            }
        }

        return Page();
    }
}
