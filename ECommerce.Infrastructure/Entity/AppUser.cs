using Microsoft.AspNetCore.Identity;

namespace ECommerce.Infrastructure.Entity;

public class AppUser:IdentityUser
{
    public string? FullName {get;set;}
    
    
    
}
