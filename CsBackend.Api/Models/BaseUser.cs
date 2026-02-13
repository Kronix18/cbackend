namespace CsBackend.Api.Models;
public abstract class BaseUser : BaseEntity
{
    public required string Username { get; set; }
    public required string Email { get; set; }
    public required string PasswordHash { get; set; }
    public required string Name { get; set; }
    public required string Surname { get; set; }
    public string AccessPlan { get; set; } = "Free";
    public int ApiLimitPerDay { get; set; } = 500;
    public int ApiLimitPerMinute { get; set; } = 30;
    public bool EmailVerified { get; set; }
    public string? EmailVerificationToken { get; set; }
    public DateTime? EmailVerificationTokenExpiry { get; set; }
    public DateTime? EmailVerifiedAt { get; set; }
    
    public abstract string GetUserType();
}

public class FreeUser : BaseUser
{
    public override string GetUserType() => "Free";
}

public class PremiumUser : BaseUser
{
    public override string GetUserType() => "Premium";
}

public class EnterpriseUser : BaseUser
{
    public override string GetUserType() => "Enterprise";
}

public class AdminUser : BaseUser
{
    public override string GetUserType() => "Admin";
}