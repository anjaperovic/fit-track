using FitTrack.Domain.Entities;
using FitTrack.Domain.Enums;
using FitTrack.Domain.Repositories;
using FitTrack.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FitTrack.Infrastructure.Repositories;

public class ClanarinaRepository : Repository<Clanarina>, IClanarinaRepository
{
    public ClanarinaRepository(FitTrackContext context) : base(context)
    {
    }

    public async Task<List<Clanarina>> GetByKorisnikIdAsync(string korisnikId) =>
        await Context.Clanarine
            .Include(c => c.TipClanarine)
            .Where(c => c.KorisnikId == korisnikId)
            .OrderByDescending(c => c.DatumPocetka)
            .ToListAsync();

    public async Task<Clanarina?> GetAktivnaZaKorisnikaAsync(string korisnikId) =>
        await Context.Clanarine
            .Include(c => c.TipClanarine)
            .Where(c => c.KorisnikId == korisnikId && c.Status == StatusClanarine.Aktivna)
            .OrderByDescending(c => c.DatumPocetka)
            .FirstOrDefaultAsync();

    public async Task<List<Clanarina>> GetIsteklePreDatumaAsync(DateTime datum, StatusClanarine trenutniStatus) =>
        await Context.Clanarine
            .Include(c => c.TipClanarine)
            .Where(c => c.Status == trenutniStatus && c.DatumIsteka <= datum)
            .ToListAsync();

    public async Task<List<Clanarina>> GetAllWithDetailsAsync() =>
        await Context.Clanarine
            .Include(c => c.TipClanarine)
            .OrderBy(c => c.KorisnikId)
            .ThenBy(c => c.DatumPocetka)
            .ToListAsync();
}
