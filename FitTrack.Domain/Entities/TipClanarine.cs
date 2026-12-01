namespace FitTrack.Domain.Entities;


public class TipClanarine
{
    public int Id { get; set; }
    public string Naziv { get; set; } = string.Empty;
    public string? Opis { get; set; }
    public decimal Cena { get; set; }
    public int TrajanjeDana { get; set; }

    
    public int? BrojTermina { get; set; }  //null=neograniceno

    public ICollection<Clanarina> Clanarine { get; set; } = new List<Clanarina>();
}
