namespace FitTrack.Domain.Entities;

public class Trener
{
    public int Id { get; set; }
    public string Ime { get; set; } = string.Empty;
    public string Prezime { get; set; } = string.Empty;
    public string Specijalnost { get; set; } = string.Empty;
    public string? Biografija { get; set; }

    public ICollection<Cas> Casovi { get; set; } = new List<Cas>();
}
