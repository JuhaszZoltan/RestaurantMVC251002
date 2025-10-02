using Microsoft.AspNetCore.Identity;

namespace RestaurantMVC251002.Models;

public class ApplicationUser : IdentityUser
{
    public ICollection<Order>? Orders { get; set; }
}
