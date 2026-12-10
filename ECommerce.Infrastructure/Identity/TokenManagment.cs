using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using ECommerce.Application.Interfaces;
using ECommerce.Infrastructure.Data.Contexts;
using ECommerce.Infrastructure.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace ECommerce.Infrastructure.Identity;

public class TokenManagment : ITokenManagment
{
    private static readonly TimeSpan RefreshSessionLifetime = TimeSpan.FromDays(7);
    private readonly AppDbContext _context;
    private readonly JWTOptions _options;

    public TokenManagment(AppDbContext context, IOptions<JWTOptions> options)
    {
        _context = context;
        _options = options.Value;
    }

    public async Task<int> AddRefreshToken(string userId, string refreshToken)
    {
        var RefreshToken = new RefreshToken
        {
            UserId = userId,
            TokenHash = HashRefreshToken(refreshToken),
            ExpiresAtUtc = DateTimeOffset.UtcNow.Add(RefreshSessionLifetime)
        };
        _context.RefreshToken.Add(RefreshToken);

        return await _context.SaveChangesAsync();


    }

    public string GenerateToken(List<Claim> @claims)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.SecretKey));

        string security_algorithm = SecurityAlgorithms.HmacSha256;
        var signingCredintional = new SigningCredentials(key, security_algorithm);

        DateTime tokenExpirationInMinuets = DateTime.UtcNow.AddMinutes(_options.TokenExpirationInMinuets);

        JwtSecurityToken token = new JwtSecurityToken(
            issuer: _options.Issuer,
            audience: _options.Audience,
            expires: tokenExpirationInMinuets,
            claims: @claims,
            signingCredentials: signingCredintional
        );

        return new JwtSecurityTokenHandler().WriteToken(token: token);

    }

    public string GetRefreshToken()
    {
        const int byteSize = 64;
        byte[] randomByte = new byte[byteSize];
        using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(randomByte);
        }

        return Convert.ToBase64String(randomByte);
    }



    public List<Claim> GetUserClaimsFromToken(string email)
    {
        var tokenHandler = new JwtSecurityTokenHandler();

        var jwtToken = tokenHandler.ReadJwtToken(email);

        if (jwtToken is not null)
        {
            return jwtToken.Claims.ToList();
        }
        else
        {
            return [];
        }

    }

    public Task<string?> GetUserIdByRefreshToken(string refreshToken)
    {
        return FindActiveRefreshToken(refreshToken, DateTimeOffset.UtcNow)
            .Select(entry => entry.UserId)
            .FirstOrDefaultAsync();
    }

    public Task<int> UpdateRefreshToken(string userId, string currentRefreshToken, string newRefreshToken)
    {
        var newHash = HashRefreshToken(newRefreshToken);
        return FindActiveRefreshToken(currentRefreshToken, DateTimeOffset.UtcNow)
            .Where(entry => entry.UserId == userId)
            .ExecuteUpdateAsync(setters => setters.SetProperty(entry => entry.TokenHash, newHash));
    }

    public async Task<bool> ValidateRefreshToken(string refreshToken)
    {
        return await GetUserIdByRefreshToken(refreshToken) is not null;
    }

    public Task<int> RevokeRefreshToken(string refreshToken)
    {
        var now = DateTimeOffset.UtcNow;
        return FindActiveRefreshToken(refreshToken, now)
            .ExecuteUpdateAsync(setters => setters.SetProperty(entry => entry.RevokedAtUtc, now));
    }

    public Task<int> RevokeUserRefreshTokens(string userId)
    {
        var now = DateTimeOffset.UtcNow;
        return _context.RefreshToken
            .Where(entry => entry.UserId == userId && entry.RevokedAtUtc == null)
            .ExecuteUpdateAsync(setters => setters.SetProperty(entry => entry.RevokedAtUtc, now));
    }

    private IQueryable<RefreshToken> FindActiveRefreshToken(string refreshToken, DateTimeOffset now)
    {
        var tokenHash = HashRefreshToken(refreshToken);
        return _context.RefreshToken.Where(entry =>
            entry.TokenHash == tokenHash && entry.RevokedAtUtc == null && entry.ExpiresAtUtc > now);
    }

    private static string HashRefreshToken(string refreshToken) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(refreshToken)));
}
