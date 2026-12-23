using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Http;
using SystemManagementSystem.DTO;
using SystemManagementSystem.Enums;

namespace SystemManagementSystem.Features.Identity.Interface;

public interface IAuthService
{
    Task<IdentityResult> RegisterUserAsync(
        RegisterAccountRequest request,
        IFormFile? profileImage,
        CancellationToken cancellationToken);
    Task<IdentityResult> VerifyEmailAsync(string email, string token, CancellationToken cancellationToken);
    Task<IdentityResult> ResendVerificationCodeAsync(string email, CancellationToken cancellationToken);
    Task<AuthLoginStatus> LoginAsync(LoginRequest request, CancellationToken cancellationToken);
    Task<IdentityResult> ForgotPasswordAsync(string email, CancellationToken cancellationToken);
    Task<bool> VerifyResetCodeAsync(string email, string token, CancellationToken cancellationToken);
    Task<IdentityResult> ResetPasswordAsync(string email, string token, string newPassword, CancellationToken cancellationToken);
}
