using System.Security.Cryptography;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SystemManagementSystem.DTO;
using SystemManagementSystem.Enums;
using SystemManagementSystem.Features.Communication.Interface;
using SystemManagementSystem.Features.Identity.Interface;
using SystemManagementSystem.Features.ProfileMedia.Interface;
using SystemManagementSystem.Models;

namespace SystemManagementSystem.Features.Identity.Service;

public sealed class AuthService : IAuthService
{
    private readonly SalesManagementSystemContext _context;
    private readonly IEmailService _emailService;
    private readonly IProfileImageService _profileImageService;
    private readonly UserManager<User> _userManager;
    private readonly SignInManager<User> _signInManager;

    public AuthService(
        SalesManagementSystemContext context,
        IEmailService emailService,
        IProfileImageService profileImageService,
        UserManager<User> userManager,
        SignInManager<User> signInManager)
    {
        _context = context;
        _emailService = emailService;
        _profileImageService = profileImageService;
        _userManager = userManager;
        _signInManager = signInManager;
    }

    public async Task<IdentityResult> RegisterUserAsync(
        RegisterAccountRequest request,
        IFormFile? profileImage,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (request.Role == UserRole.Admin || !Enum.IsDefined(request.Role))
        {
            return Failed("The selected role cannot be registered publicly.");
        }

        var email = request.Email.Trim();
        if (await _userManager.FindByEmailAsync(email) is not null)
        {
            return DuplicateEmail();
        }

        var userId = Guid.NewGuid();
        string? imagePath = null;
        if (profileImage is not null)
        {
            try
            {
                imagePath = await _profileImageService.UploadAsync(profileImage, userId, cancellationToken);
            }
            catch (InvalidOperationException exception)
            {
                return Failed(exception.Message, "ProfileImage");
            }
        }

        var user = new User
        {
            Id = userId,
            UserName = request.UserName.Trim(),
            Email = email,
            Phone = request.Phone.Trim(),
            Address = request.Address,
            Role = request.Role,
            ImagePath = imagePath
        };

        var result = await _userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
        {
            return result;
        }

        result = await _userManager.AddToRoleAsync(user, request.Role.ToString());
        if (!result.Succeeded)
        {
            await _userManager.DeleteAsync(user);
            return result;
        }

        var verificationCode = CreateVerificationCode(user.Id, VerificationCodeType.EmailVerification);
        _context.VerificationCodes.Add(verificationCode);
        await _context.SaveChangesAsync(cancellationToken);

        await SendCodeEmailAsync(email, "NOV - Email Verification Code",
            verificationCode.Token, "verify your email", cancellationToken);

        return result;
    }

    public async Task<IdentityResult> VerifyEmailAsync(string email, string token, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var user = await _userManager.FindByEmailAsync(email);
        if (user is null)
        {
            return Failed("User not found.");
        }

        var verificationCode = await FindValidCodeAsync(
            user.Id,
            VerificationCodeType.EmailVerification,
            token,
            cancellationToken);
        if (verificationCode is null)
        {
            return Failed("Invalid, expired, or used verification code.");
        }

        user.EmailConfirmed = true;
        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            return result;
        }

        verificationCode.UsedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync(cancellationToken);
        return IdentityResult.Success;
    }

    public async Task<IdentityResult> ResendVerificationCodeAsync(string email, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var user = await _userManager.FindByEmailAsync(email);
        if (user is null)
        {
            return Failed("User not found.");
        }

        if (user.EmailConfirmed)
        {
            return Failed("Email is already verified.");
        }

        var verificationCode = CreateVerificationCode(user.Id, VerificationCodeType.EmailVerification);
        _context.VerificationCodes.Add(verificationCode);
        await _context.SaveChangesAsync(cancellationToken);

        await SendCodeEmailAsync(email, "NOV - Email Verification Code",
            verificationCode.Token, "verify your email", cancellationToken);

        return IdentityResult.Success;
    }

    public async Task<AuthLoginStatus> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user is null)
        {
            return AuthLoginStatus.InvalidCredentials;
        }

        if (!await _userManager.CheckPasswordAsync(user, request.Password))
        {
            await _userManager.AccessFailedAsync(user);
            return await _userManager.IsLockedOutAsync(user)
                ? AuthLoginStatus.LockedOut
                : AuthLoginStatus.InvalidCredentials;
        }

        if (!user.EmailConfirmed)
        {
            return AuthLoginStatus.EmailNotVerified;
        }

        if (user.IsBlocked)
        {
            return AuthLoginStatus.Blocked;
        }

        if (await _userManager.IsLockedOutAsync(user))
        {
            return AuthLoginStatus.LockedOut;
        }

        await _userManager.ResetAccessFailedCountAsync(user);
        await _signInManager.SignInAsync(user, request.RememberMe);
        return AuthLoginStatus.Success;
    }

    public async Task<IdentityResult> ForgotPasswordAsync(string email, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        email = email.Trim();
        var user = await _userManager.FindByEmailAsync(email);
        if (user is null)
        {
            return IdentityResult.Success;
        }

        var verificationCode = CreateVerificationCode(user.Id, VerificationCodeType.PasswordReset);
        _context.VerificationCodes.Add(verificationCode);
        await _context.SaveChangesAsync(cancellationToken);

        await SendCodeEmailAsync(email, "NOV - Password Reset Code",
            verificationCode.Token, "reset your password", cancellationToken);

        return IdentityResult.Success;
    }

    public async Task<bool> VerifyResetCodeAsync(string email, string token, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var user = await _userManager.FindByEmailAsync(email);
        if (user is null)
        {
            return false;
        }

        return await FindValidCodeAsync(
            user.Id,
            VerificationCodeType.PasswordReset,
            token,
            cancellationToken) is not null;
    }

    public async Task<IdentityResult> ResetPasswordAsync(string email, string token, string newPassword, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        email = email.Trim();
        var user = await _userManager.FindByEmailAsync(email);
        if (user is null)
        {
            return Failed("Invalid, expired, or used reset code.");
        }

        var verificationCode = await FindValidCodeAsync(
            user.Id,
            VerificationCodeType.PasswordReset,
            token,
            cancellationToken);
        if (verificationCode is null)
        {
            return Failed("Invalid, expired, or used reset code.");
        }

        var resetToken = await _userManager.GeneratePasswordResetTokenAsync(user);
        var result = await _userManager.ResetPasswordAsync(user, resetToken, newPassword);
        if (!result.Succeeded)
        {
            return result;
        }

        verificationCode.UsedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync(cancellationToken);
        return IdentityResult.Success;
    }

    private Task SendCodeEmailAsync(string email, string subject, string token, string purpose, CancellationToken cancellationToken)
    {
        return _emailService.SendEmailAsync(email, subject,
            $"<p>Your code to {purpose} is: <strong>{token}</strong></p><p>This code expires in 15 minutes.</p>",
            cancellationToken);
    }

    private Task<VerificationCode?> FindValidCodeAsync(
        Guid userId,
        VerificationCodeType type,
        string token,
        CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        return _context.VerificationCodes
            .Where(item => item.UserId == userId &&
                item.Type == type &&
                item.Token == token &&
                item.UsedAt == null &&
                item.ExpiresAt > now)
            .OrderByDescending(item => item.ExpiresAt)
            .FirstOrDefaultAsync(cancellationToken);
    }

    private static VerificationCode CreateVerificationCode(Guid userId, VerificationCodeType type)
    {
        return new VerificationCode
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Token = RandomNumberGenerator.GetInt32(100000, 1_000_000).ToString("D6"),
            ExpiresAt = DateTime.UtcNow.AddMinutes(15),
            Type = type
        };
    }

    private static IdentityResult DuplicateEmail()
    {
        return IdentityResult.Failed(new IdentityError
        {
            Code = "DuplicateEmail",
            Description = "An account with this email already exists."
        });
    }

    private static IdentityResult Failed(string description, string? code = null)
    {
        return IdentityResult.Failed(new IdentityError
        {
            Code = code ?? string.Empty,
            Description = description
        });
    }
}
