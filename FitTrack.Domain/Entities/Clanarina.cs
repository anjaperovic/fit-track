using FitTrack.Domain.Enums;

namespace FitTrack.Domain.Entities;


public class Clanarina
{
    public int Id { get; set; }

    
    public string KorisnikId { get; set; } = string.Empty;

    public int TipClanarineId { get; set; }
    public TipClanarine? TipClanarine { get; set; }

    public DateTime DatumPocetka { get; set; }
    public DateTime DatumIsteka { get; set; }

    
    public int? BrojPreostalihTermina { get; set; }      // Null ako je tip članarine neograničen. Umanjuje se pri svakoj uspešnoj rezervaciji.

    public StatusClanarine Status { get; set; } = StatusClanarine.Aktivna;

    public bool AutoObnavljanje { get; set; }

    public ICollection<Rezervacija> Rezervacije { get; set; } = new List<Rezervacija>();
}
