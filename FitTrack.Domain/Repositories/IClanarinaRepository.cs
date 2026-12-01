using FitTrack.Domain.Entities;
using FitTrack.Domain.Enums;

namespace FitTrack.Domain.Repositories;

public interface IClanarinaRepository : IRepository<Clanarina>
{
    Task<List<Clanarina>> GetByKorisnikIdAsync(string korisnikId);

    Task<Clanarina?> GetAktivnaZaKorisnikaAsync(string korisnikId);   //za trenutno aktivnu clanarinu korisnika

    Task<List<Clanarina>> GetIsteklePreDatumaAsync(DateTime datum, StatusClanarine trenutniStatus);

    Task<List<Clanarina>> GetAllWithDetailsAsync();
}
