using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SystemManagementSystem.DTO;
using SystemManagementSystem.Features.ProfileMedia.Interface;
using SystemManagementSystem.Models;


namespace SystemManagementSystem.Pages.Profile;

public class EditModel : PageModel
{
    private readonly UserManager<User> _userManager;
    private readonly IProfileImageService _profileImageService;

    public EditModel(UserManager<User> userManager, IProfileImageService profileImageService)
    {
        _userManager = userManager;
        _profileImageService = profileImageService;
    }

    [BindProperty]
    public EditProfile Input { get; set; } = new();

    [BindProperty]
    public IFormFile? ProfileImage { get; set; }

    public string? CurrentImagePath { get; private set; }

    public async Task<IActionResult> OnGetAsync()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return Challenge();
        }

        Input.UserName = user.UserName ?? string.Empty;
        Input.Email = user.Email ?? string.Empty;
        Input.Phone = user.Phone;
        Input.Address = user.Address;
        CurrentImagePath = user.ImagePath;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return Challenge();
        }

        CurrentImagePath = user.ImagePath;
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var userName = Input.UserName.Trim();

        var existingUserName = await _userManager.FindByNameAsync(userName);
        if (existingUserName is not null && existingUserName.Id != user.Id)
        {
            ModelState.AddModelError("Input.UserName", "That username is already in use.");
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        if (!string.Equals(user.UserName, userName, StringComparison.Ordinal))
        {
            var userNameResult = await _userManager.SetUserNameAsync(user, userName);
            if (!userNameResult.Succeeded)
            {
                foreach (var error in userNameResult.Errors)
                {
                    ModelState.AddModelError("Input.UserName", error.Description);
                }

                return Page();
            }
        }

        user.Phone = Input.Phone.Trim();
        user.Address = Input.Address.Trim();

        if (ProfileImage is not null)
        {
            try
            {
                user.ImagePath = await _profileImageService.UploadAsync(
                    ProfileImage,
                    user.Id,
                    HttpContext.RequestAborted);
            }
            catch (InvalidOperationException exception)
            {
                CurrentImagePath = user.ImagePath;
                ModelState.AddModelError(nameof(ProfileImage), exception.Message);
                return Page();
            }
        }

        var updateResult = await _userManager.UpdateAsync(user);
        if (!updateResult.Succeeded)
        {
            foreach (var error in updateResult.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            CurrentImagePath = user.ImagePath;
            return Page();
        }

        TempData["StatusMessage"] = "Your profile was updated.";

        return RedirectToPage("/Profile/Index");
    }
}
