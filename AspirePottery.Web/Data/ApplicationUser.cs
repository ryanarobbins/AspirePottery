using Microsoft.AspNetCore.Identity;

namespace AspirePottery.Web.Data;

public class ApplicationUser : IdentityUser
{
    public string? DisplayName { get; set; }
}
