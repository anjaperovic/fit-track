using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using FitTrack.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace FitTrack.Infrastructure.Services;

public class JwtTokenService
{
    private readonly IConfiguration _configuration;
    private readonly UserManager<Korisnik> _userManager;

    public JwtTokenService(IConfiguration configuration, UserManager<Korisnik> userManager)
    {
        _configuration = configuration;
        _userManager = userManager;
    }

    public async Task<string> CreateTokenAsync(Korisnik korisnik)
    {
        var uloge = await _userManager.GetRolesAsync(korisnik);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, korisnik.Id),
            new(ClaimTypes.Email, korisnik.Email ?? string.Empty),
            new(ClaimTypes.GivenName, korisnik.Ime),
            new("prezime", korisnik.Prezime)
        };
        claims.AddRange(uloge.Select(uloga => new Claim(ClaimTypes.Role, uloga)));

        var jwtSection = _configuration.GetSection("Jwt");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSection["Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: jwtSection["Issuer"],
            audience: jwtSection["Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
