using FitTrack.Domain.Entities;

namespace FitTrack.Domain.Repositories;

public interface ITrenerRepository : IRepository<Trener>
{
    Task<bool> ImaZakazaneCasoveAsync(int trenerId);
}
