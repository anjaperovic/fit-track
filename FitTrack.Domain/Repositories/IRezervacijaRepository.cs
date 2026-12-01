using FitTrack.Domain.Entities;

namespace FitTrack.Domain.Repositories;

public interface IRezervacijaRepository : IRepository<Rezervacija>
{
    Task<List<Rezervacija>> GetByKorisnikIdAsync(string korisnikId);
    Task<Rezervacija?> GetByIdWithDetailsAsync(int id);
    Task<bool> PostojiAktivnaRezervacijaAsync(string korisnikId, int casId);

    Task<List<Rezervacija>> GetAktivneZaClanarinuAsync(int clanarinaId);  //aktivne rezervacije vezane za tu odredjenu clanarinu, zajedno sa casom

    Task<List<Rezervacija>> GetZaOznacavanjeIskoriscenihAsync(DateTime datum);

    Task<List<Rezervacija>> GetAllWithDetailsAsync();
}
