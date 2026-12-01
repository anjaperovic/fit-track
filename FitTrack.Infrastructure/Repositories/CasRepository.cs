using FitTrack.Domain.Entities;
using FitTrack.Domain.Enums;
using FitTrack.Domain.Repositories;
using FitTrack.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FitTrack.Infrastructure.Repositories;

public class CasRepository : Repository<Cas>, ICasRepository
{
    public CasRepository(FitTrackContext context) : base(context)
    {
    }

    public async Task<Cas?> GetByIdWithDetailsAsync(int id) =>
        await Context.Casovi
            .Include(c => c.Trener)
            .Include(c => c.Rezervacije)
            .FirstOrDefaultAsync(c => c.Id == id);

    public async Task<List<Cas>> GetAllWithDetailsAsync() =>
        await Context.Casovi
            .Include(c => c.Trener)
            .Include(c => c.Rezervacije)
            .OrderBy(c => c.Termin)
            .ToListAsync();

    public async Task<List<Cas>> GetZaOznacavanjeOdrzanihAsync(DateTime datum) =>
        await Context.Casovi
            .Where(c => c.Status == StatusCasa.Zakazan && c.Termin <= datum)
            .ToListAsync();
}
