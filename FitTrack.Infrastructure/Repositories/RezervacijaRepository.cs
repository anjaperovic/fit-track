using FitTrack.Domain.Entities;
using FitTrack.Domain.Enums;
using FitTrack.Domain.Repositories;
using FitTrack.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FitTrack.Infrastructure.Repositories;

public class RezervacijaRepository : Repository<Rezervacija>, IRezervacijaRepository
{
    public RezervacijaRepository(FitTrackContext context) : base(context)
    {
    }

    public async Task<List<Rezervacija>> GetByKorisnikIdAsync(string korisnikId) =>
        await Context.Rezervacije
            .Include(r => r.Cas)!.ThenInclude(c => c!.Trener)
            .Where(r => r.KorisnikId == korisnikId)
            .OrderByDescending(r => r.DatumRezervacije)
            .ToListAsync();

    public async Task<Rezervacija?> GetByIdWithDetailsAsync(int id) =>
        await Context.Rezervacije
            .Include(r => r.Cas)!.ThenInclude(c => c!.Trener)
            .Include(r => r.Clanarina)
            .FirstOrDefaultAsync(r => r.Id == id);

    public async Task<bool> PostojiAktivnaRezervacijaAsync(string korisnikId, int casId) =>
        await Context.Rezervacije.AnyAsync(r =>
            r.KorisnikId == korisnikId && r.CasId == casId && r.Status == StatusRezervacije.Rezervisano);

    public async Task<List<Rezervacija>> GetAktivneZaClanarinuAsync(int clanarinaId) =>
        await Context.Rezervacije
            .Include(r => r.Cas)
            .Where(r => r.ClanarinaId == clanarinaId && r.Status == StatusRezervacije.Rezervisano)
            .ToListAsync();

    public async Task<List<Rezervacija>> GetZaOznacavanjeIskoriscenihAsync(DateTime datum) =>
        await Context.Rezervacije
            .Include(r => r.Cas)
            .Where(r => r.Status == StatusRezervacije.Rezervisano && r.Cas!.Termin <= datum)
            .ToListAsync();

    public async Task<List<Rezervacija>> GetAllWithDetailsAsync() =>
        await Context.Rezervacije
            .Include(r => r.Cas)!.ThenInclude(c => c!.Trener)
            .OrderByDescending(r => r.DatumRezervacije)
            .ToListAsync();
}
