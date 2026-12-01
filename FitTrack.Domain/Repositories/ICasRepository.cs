using FitTrack.Domain.Entities;

namespace FitTrack.Domain.Repositories;

public interface ICasRepository : IRepository<Cas>
{
    Task<Cas?> GetByIdWithDetailsAsync(int id);  //jedan cas sa info o treneru i rezervacijama

    
    Task<List<Cas>> GetAllWithDetailsAsync();

    Task<List<Cas>> GetZaOznacavanjeOdrzanihAsync(DateTime datum);
}
