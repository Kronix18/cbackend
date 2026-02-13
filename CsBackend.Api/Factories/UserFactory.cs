using CsBackend.Api.Models;

namespace CsBackend.Api.Factories;
public class UserFactory : IUserFactory
{
    public BaseUser CreateUser(string username, string email, 
        string name, string surname, string passwordHash, string role)
    {
        BaseUser user = role.ToLower() switch
        {
            "premium" => CreatePremiumUser(username, email, name, surname, passwordHash),
            "admin" => CreateAdminUser(username, email, name, surname, passwordHash),
            "enterprise" => CreateEnterpriseUser(username, email, name, surname, passwordHash),
            _ => CreateFreeUser(username, email, name, surname, passwordHash)
        };
        
        return user;
    }

    private static BaseUser CreateFreeUser(string username, string email, string name, string surname, string passwordHash)
    {
        return new FreeUser
        {
            Username = username,
            Email = email,
            Name = name,
            Surname = surname,
            PasswordHash = passwordHash,
            AccessPlan = "Free",
            ApiLimitPerDay = 500,
            ApiLimitPerMinute = 30,
            EmailVerificationTokenExpiry = DateTime.UtcNow.AddHours(24)
        };
    }

    private static BaseUser CreatePremiumUser(string username, string email, string name, string surname, string passwordHash)
    {
        return new PremiumUser
        {
            Username = username,
            Email = email,
            Name = name,
            Surname = surname,
            PasswordHash = passwordHash,
            AccessPlan = "Premium",
            ApiLimitPerDay = 5000,
            ApiLimitPerMinute = 300,
            EmailVerificationTokenExpiry = DateTime.UtcNow.AddHours(24)
        };
    }

    private static BaseUser CreateEnterpriseUser(string username, string email, string name, string surname, string passwordHash)
    {
        return new EnterpriseUser
        {
            Username = username,
            Email = email,
            Name = name,
            Surname = surname,
            PasswordHash = passwordHash,
            AccessPlan = "Enterprise",
            ApiLimitPerDay = 50000,
            ApiLimitPerMinute = 1000,
            EmailVerificationTokenExpiry = DateTime.UtcNow.AddHours(24)
        };
    }

    private static BaseUser CreateAdminUser(string username, string email, string name, string surname, string passwordHash)
    {
        return new AdminUser
        {
            Username = username,
            Email = email,
            Name = name,
            Surname = surname,
            PasswordHash = passwordHash,
            AccessPlan = "Admin",
            ApiLimitPerDay = 100000,
            ApiLimitPerMinute = 2000,
            EmailVerificationTokenExpiry = DateTime.UtcNow.AddHours(24)
        };
    }
}