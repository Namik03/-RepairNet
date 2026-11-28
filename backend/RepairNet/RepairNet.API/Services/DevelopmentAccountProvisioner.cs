using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RepairNet.API.Context;
using RepairNet.API.Models;
using RepairNet.API.Security;

namespace RepairNet.API.Services;

public static class DevelopmentAccountProvisioner
{
    public static async Task ProvisionAsync(IServiceProvider services, IConfiguration configuration)
    {
        if (!configuration.GetValue<bool>("DemoProvisioning:Enabled")) return;
        var email = configuration["DemoProvisioning:AdminEmail"]?.Trim().ToLowerInvariant();
        var password = configuration["DemoProvisioning:AdminPassword"];
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password) || password.Length < 12)
            throw new InvalidOperationException("Development admin provisioning requires an email and a password of at least 12 characters.");

        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<MyDbContext>();
        if (await db.User.AnyAsync(u => u.Email == email)) return;
        if (!await db.Role.AnyAsync(r => r.RoleId == RoleNames.AdministratorId))
            throw new InvalidOperationException("Apply the RepairNet database migrations before enabling demo provisioning.");

        var user = new User { FirstName = "Local", LastName = "Administrator", Email = email, RoleId = RoleNames.AdministratorId, Status = true, CreatedAt = DateTime.UtcNow };
        user.PasswordHash = new PasswordHasher<User>().HashPassword(user, password);
        db.User.Add(user);
        await db.SaveChangesAsync();
    }
}
