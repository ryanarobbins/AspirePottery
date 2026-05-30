using Microsoft.AspNetCore.Identity;

namespace AspirePottery.Web.Data;

public static class IdentitySeeder
{
    public const string DemoEmail = "demo@clayandfirestudio.com";
    public const string DemoPassword = "demo123";

    public static async Task SeedAsync(UserManager<ApplicationUser> userManager)
    {
        if (await userManager.FindByEmailAsync(DemoEmail) is not null) return;

        var user = new ApplicationUser
        {
            UserName = DemoEmail,
            Email = DemoEmail,
            DisplayName = "Demo User",
            EmailConfirmed = true
        };

        await userManager.CreateAsync(user, DemoPassword);
    }
}
