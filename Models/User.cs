using Microsoft.AspNetCore.Identity;
using SystemManagementSystem.Enums;


namespace SystemManagementSystem.Models;


public sealed class User : IdentityUser<Guid>
{
    public string Phone { get; set; } = null!;

    public string Address { get; set; } = null!;

    public string? ImagePath { get; set; }

    public bool IsBlocked { get; set; } = false;

    public UserRole Role { get; set; } = UserRole.SalesOperator;

    public override bool EmailConfirmed { get; set; } = false;

}
