using FitTrack.Infrastructure.Identity;
using FitTrack.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace FitTrack.API.Controllers;

public record RegistracijaRequest(string Ime, string Prezime, string Email, string Lozinka);
public record LoginRequest(string Email, string Lozinka);
public record AuthResponse(string Token, string Ime, string Prezime, string Email, IList<string> Uloge);

[ApiController]
[Route("auth")]
public class AuthController : ControllerBase
{
    private readonly UserManager<Korisnik> _userManager;
    private readonly JwtTokenService _tokenService;

    public AuthController(UserManager<Korisnik> userManager, JwtTokenService tokenService)
    {
        _userManager = userManager;
        _tokenService = tokenService;
    }

    [HttpPost("registracija")]
    [AllowAnonymous]
    public async Task<IActionResult> Registracija(RegistracijaRequest request)
    {
        var korisnik = new Korisnik
        {
            UserName = request.Email,
            Email = request.Email,
            Ime = request.Ime,
            Prezime = request.Prezime
        };

        var rezultat = await _userManager.CreateAsync(korisnik, request.Lozinka);
        if (!rezultat.Succeeded)
        {
            return BadRequest(new { poruka = "Registracija nije uspela.", greske = rezultat.Errors.Select(e => e.Description) });
        }

        await _userManager.AddToRoleAsync(korisnik, "Clan");

        var token = await _tokenService.CreateTokenAsync(korisnik);
        return Ok(new AuthResponse(token, korisnik.Ime, korisnik.Prezime, korisnik.Email!, new List<string> { "Clan" }));
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var korisnik = await _userManager.FindByEmailAsync(request.Email);
        if (korisnik is null || !await _userManager.CheckPasswordAsync(korisnik, request.Lozinka))
        {
            return Unauthorized(new { poruka = "Pogrešan email ili lozinka." });
        }

        var uloge = await _userManager.GetRolesAsync(korisnik);
        var token = await _tokenService.CreateTokenAsync(korisnik);

        return Ok(new AuthResponse(token, korisnik.Ime, korisnik.Prezime, korisnik.Email!, uloge));
    }
}
