using FitTrack.Domain.Repositories;
using FitTrack.Infrastructure.Data;

namespace FitTrack.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly FitTrackContext _context;

    private ITrenerRepository? _treneri;
    private ITipClanarineRepository? _tipoviClanarina;
    private IClanarinaRepository? _clanarine;
    private ICasRepository? _casovi;
    private IRezervacijaRepository? _rezervacije;


    public UnitOfWork(FitTrackContext context)
    {
        _context = context;
    }

    public ITrenerRepository Treneri => _treneri ??= new TrenerRepository(_context);
    public ITipClanarineRepository TipoviClanarina => _tipoviClanarina ??= new TipClanarineRepository(_context);
    public IClanarinaRepository Clanarine => _clanarine ??= new ClanarinaRepository(_context);
    public ICasRepository Casovi => _casovi ??= new CasRepository(_context);
    public IRezervacijaRepository Rezervacije => _rezervacije ??= new RezervacijaRepository(_context);
    public async Task<int> SaveChangesAsync() => await _context.SaveChangesAsync();
}
