using System;
using System.Collections.Generic;
using SystemManagementSystem.Enums;
namespace SystemManagementSystem.Models;

public sealed class VerificationCode
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public string Token { get; set; } = null!;

    public VerificationCodeType Type { get; set; }

    public DateTime ExpiresAt { get; set; }

    public DateTime? UsedAt { get; set; } = null;

    public User User { get; set; } = null!;
}