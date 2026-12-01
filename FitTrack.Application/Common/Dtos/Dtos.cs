namespace FitTrack.Application.Common.Dtos;

public record TrenerDto(int Id, string Ime, string Prezime, string Specijalnost, string? Biografija);

public record TipClanarineDto(int Id, string Naziv, string? Opis, decimal Cena, int TrajanjeDana, int? BrojTermina);

public record CasDto(
    int Id,
    string Naziv,
    string? Opis,
    int TrenerId,
    string TrenerImePrezime,
    string Specijalnost,
    DateTime Termin,
    int TrajanjeMinuta,
    int Kapacitet,
    int BrojSlobodnihMesta,
    string Status);

public record ClanarinaDto(
    int Id,
    string KorisnikId,
    int TipClanarineId,
    string NazivTipa,
    DateTime DatumPocetka,
    DateTime DatumIsteka,
    int? BrojPreostalihTermina,
    string Status,
    bool AutoObnavljanje);

public record AdminClanarinaDto(
    int Id,
    string KorisnikId,
    string KorisnikImePrezime,
    string KorisnikEmail,
    int TipClanarineId,
    string NazivTipa,
    DateTime DatumPocetka,
    DateTime DatumIsteka,
    int? BrojPreostalihTermina,
    string Status,
    bool AutoObnavljanje);

public record RezervacijaDto(
    int Id,
    int CasId,
    string NazivCasa,
    DateTime TerminCasa,
    string TrenerImePrezime,
    DateTime DatumRezervacije,
    string Status);

public record AdminRezervacijaDto(
    int Id,
    string KorisnikId,
    string KorisnikImePrezime,
    string KorisnikEmail,
    int CasId,
    string NazivCasa,
    DateTime TerminCasa,
    string TrenerImePrezime,
    DateTime DatumRezervacije,
    string Status);

