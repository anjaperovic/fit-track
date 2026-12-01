namespace FitTrack.Domain.Repositories;


public interface IUnitOfWork
{
    ITrenerRepository Treneri { get; }
    ITipClanarineRepository TipoviClanarina { get; }
    IClanarinaRepository Clanarine { get; }
    ICasRepository Casovi { get; }
    IRezervacijaRepository Rezervacije { get; }


    Task<int> SaveChangesAsync();
}
