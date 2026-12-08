using System.Globalization;
using System.Security.Claims;

namespace ECommerce.Application.Interfaces;

public interface ITokenManagment
{
    string GetRefreshToken();

    List<Claim> GetUserClaimsFromToken(string email);

    Task<bool> ValidateRefreshToken(string refreshToken);

    Task<string?> GetUserIdByRefreshToken(string refreshToken);

    Task<int> AddRefreshToken(string userId, string refreshToken);

    Task<int> UpdateRefreshToken(string userId, string currentRefreshToken, string newRefreshToken);

    string GenerateToken(List<Claim> claims);



}
