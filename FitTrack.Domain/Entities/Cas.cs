using FitTrack.Domain.Enums;

namespace FitTrack.Domain.Entities;

public class Cas
{
    public int Id { get; set; }
    public string Naziv { get; set; } = string.Empty;
    public string? Opis { get; set; }

    public int TrenerId { get; set; }
    public Trener? Trener { get; set; }

    public DateTime Termin { get; set; }
    public int TrajanjeMinuta { get; set; }
    public int Kapacitet { get; set; }

    public StatusCasa Status { get; set; } = StatusCasa.Zakazan;

    public ICollection<Rezervacija> Rezervacije { get; set; } = new List<Rezervacija>();

    public int BrojZauzetihMesta => Rezervacije.Count(r => r.Status != StatusRezervacije.Otkazano);

    public int BrojSlobodnihMesta => Kapacitet - BrojZauzetihMesta;
}
