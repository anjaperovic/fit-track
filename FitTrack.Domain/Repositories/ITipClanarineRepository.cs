using FitTrack.Domain.Entities;

namespace FitTrack.Domain.Repositories;

public interface ITipClanarineRepository : IRepository<TipClanarine>
{
    Task<bool> PostojiKupljenaClanarinaAsync(int tipClanarineId);
}
