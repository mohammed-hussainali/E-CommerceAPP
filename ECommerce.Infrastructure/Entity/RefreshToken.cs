namespace ECommerce.Infrastructure.Entity;

public class RefreshToken
{
    public Guid Id {get;set;}

    public string UserId { get; set; } = string.Empty;
    
    public string TokenHash { get; set; } = string.Empty;
    public DateTimeOffset ExpiresAtUtc { get; set; }
    public DateTimeOffset? RevokedAtUtc { get; set; }
}
