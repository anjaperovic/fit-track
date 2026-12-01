using Microsoft.AspNetCore.Identity;

namespace FitTrack.Infrastructure.Identity;

public class Korisnik : IdentityUser
{
    public string Ime { get; set; } = string.Empty;
    public string Prezime { get; set; } = string.Empty;
    public DateTime DatumRegistracije { get; set; } = DateTime.UtcNow;
}
