using System.ComponentModel.DataAnnotations;
using SystemManagementSystem.Enums;


namespace SystemManagementSystem.DTO;

public sealed class RegisterAccountRequest
{
    [Required, StringLength(50)]
    public required string UserName { get; set; }

    [Required, Phone, StringLength(20)]
    public required string Phone { get; set; }

    [Required, EmailAddress, StringLength(256)]
    public required string Email { get; set; }

    [Required, StringLength(100)]
    public required string Address { get; set; }

    [Required, MinLength(9)]
    public required string Password { get; set; }

    [Required]
    public UserRole Role { get; set; } = UserRole.SalesOperator;
}

public sealed class LoginRequest
{
    [Required, EmailAddress]
    public required string Email { get; set; }

    [Required]
    public required string Password { get; set; }

    public bool RememberMe { get; set; }
}

public sealed class VerifyEmailRequest
{
    [Required, EmailAddress]
    public required string Email { get; set; }

    [Required, StringLength(6, MinimumLength = 6)]
    public required string Token { get; set; }
}

public sealed class ResendVerificationRequest
{
    [Required, EmailAddress]
    public required string Email { get; set; }
}

public sealed class ForgotPasswordRequest
{
    [Required, EmailAddress]
    public required string Email { get; set; }
}

public sealed class VerifyResetCodeRequest
{
    [Required, EmailAddress]
    public required string Email { get; set; }

    [Required, StringLength(6, MinimumLength = 6)]
    public required string Token { get; set; }
}

public sealed class ResetPasswordRequest
{
    [Required, EmailAddress]
    public required string Email { get; set; }

    [Required, StringLength(6, MinimumLength = 6)]
    public required string Token { get; set; }

    [Required, MinLength(9)]
    public required string NewPassword { get; set; }

    [Required, Compare(nameof(NewPassword))]
    public required string ConfirmPassword { get; set; }
}
