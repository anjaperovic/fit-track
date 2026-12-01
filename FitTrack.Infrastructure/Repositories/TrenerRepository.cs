using FitTrack.Domain.Entities;
using FitTrack.Domain.Enums;
using FitTrack.Domain.Repositories;
using FitTrack.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FitTrack.Infrastructure.Repositories;

public class TrenerRepository : Repository<Trener>, ITrenerRepository
{
    public TrenerRepository(FitTrackContext context) : base(context)
    {
    }

    public async Task<bool> ImaZakazaneCasoveAsync(int trenerId) =>
        await Context.Casovi.AnyAsync(c => c.TrenerId == trenerId && c.Status == StatusCasa.Zakazan);
}
