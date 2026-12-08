using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using ECommerce.Application.Interfaces;
using ECommerce.Infrastructure.Data.Contexts;
using ECommerce.Infrastructure.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace ECommerce.Infrastructure.Identity;

public class TokenManagment : ITokenManagment
{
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
            Token = refreshToken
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

    public async Task<string> GetUserIdByRefreshToken(string refreshToken)
    {
        return (await _context.RefreshToken.FirstOrDefaultAsync(u => u.Token == refreshToken))!.UserId;
    }

    public async Task<int> UpdateRefreshToken(string userId, string refreshToken)
    {
        var user = await _context.RefreshToken.FirstOrDefaultAsync(x => x.Token == refreshToken);
        if (user is null)
            return -1;

        user.Token = refreshToken;
        return await _context.SaveChangesAsync();
    }

    public async Task<bool> ValidateRefreshToken(string refreshToken)
    {
        var user = await _context.RefreshToken.FirstOrDefaultAsync(x => x.Token == refreshToken);

        return user != null;

    }
}
