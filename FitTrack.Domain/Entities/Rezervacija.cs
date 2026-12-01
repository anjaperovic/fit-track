using FitTrack.Domain.Enums;

namespace FitTrack.Domain.Entities;

public class Rezervacija
{
    public int Id { get; set; }

    public int CasId { get; set; }
    public Cas? Cas { get; set; }

    public string KorisnikId { get; set; } = string.Empty;

    public int ClanarinaId { get; set; }
    public Clanarina? Clanarina { get; set; }

    public DateTime DatumRezervacije { get; set; } = DateTime.UtcNow;
    public StatusRezervacije Status { get; set; } = StatusRezervacije.Rezervisano;
}
