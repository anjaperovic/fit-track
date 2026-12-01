using FitTrack.Application.Common.Exceptions;
using FitTrack.Domain.Enums;
using FitTrack.Domain.Repositories;
using MediatR;

namespace FitTrack.Application.Features.Clanarine.Commands.OtkaziClanarinu;

public class OtkaziClanarinuCommandHandler : IRequestHandler<OtkaziClanarinuCommand>
{
    private readonly IUnitOfWork _uow;

    public OtkaziClanarinuCommandHandler(IUnitOfWork uow) => _uow = uow;

    public async Task Handle(OtkaziClanarinuCommand request, CancellationToken cancellationToken)
    {
        var clanarina = await _uow.Clanarine.GetByIdAsync(request.ClanarinaId)
            ?? throw new NotFoundException(nameof(Domain.Entities.Clanarina), request.ClanarinaId);

        if (clanarina.KorisnikId != request.KorisnikId)
        {
            throw new BusinessRuleException("Ne možete otkazati tuđu članarinu.");
        }

        if (clanarina.Status != StatusClanarine.Aktivna)
        {
            throw new BusinessRuleException("Samo aktivna članarina može da se otkaže.");
        }

        clanarina.Status = StatusClanarine.Otkazana;
        clanarina.AutoObnavljanje = false;

        _uow.Clanarine.Update(clanarina);

        // Otkazivanje članarine je namerna odluka korisnika da je više ne koristi, pa se
        // kaskadno otkazuju i sve buduće rezervacije koje se oslanjaju na nju - za razliku
        // od isteka članarine na vreme (ClanarinaObnavljanjeService), koji rezervacije ne dira,
        // jer korisnik do termina časa još uvek može da obnovi članarinu.
        var aktivneRezervacije = await _uow.Rezervacije.GetAktivneZaClanarinuAsync(clanarina.Id);
        foreach (var rezervacija in aktivneRezervacije.Where(r => r.Cas is not null && r.Cas.Termin > DateTime.UtcNow))
        {
            rezervacija.Status = StatusRezervacije.Otkazano;
            _uow.Rezervacije.Update(rezervacija);
        }

        await _uow.SaveChangesAsync();
    }
}
