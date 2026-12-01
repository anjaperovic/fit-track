using FitTrack.Domain.Entities;
using FitTrack.Domain.Repositories;
using FitTrack.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FitTrack.Infrastructure.Repositories;

public class TipClanarineRepository : Repository<TipClanarine>, ITipClanarineRepository
{
    public TipClanarineRepository(FitTrackContext context) : base(context)
    {
    }

    public async Task<bool> PostojiKupljenaClanarinaAsync(int tipClanarineId) =>
        await Context.Clanarine.AnyAsync(c => c.TipClanarineId == tipClanarineId);
}
