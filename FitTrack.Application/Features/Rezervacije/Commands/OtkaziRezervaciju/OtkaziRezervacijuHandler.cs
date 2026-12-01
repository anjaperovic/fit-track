using FitTrack.Application.Common.Exceptions;
using FitTrack.Domain.Enums;
using FitTrack.Domain.Repositories;
using MediatR;

namespace FitTrack.Application.Features.Rezervacije.Commands.OtkaziRezervaciju;

public class OtkaziRezervacijuCommandHandler : IRequestHandler<OtkaziRezervacijuCommand>
{
    private readonly IUnitOfWork _uow;

    public OtkaziRezervacijuCommandHandler(IUnitOfWork uow) => _uow = uow;

    public async Task Handle(OtkaziRezervacijuCommand request, CancellationToken cancellationToken)
    {
        var rezervacija = await _uow.Rezervacije.GetByIdWithDetailsAsync(request.RezervacijaId)
            ?? throw new NotFoundException(nameof(Domain.Entities.Rezervacija), request.RezervacijaId);

        if (rezervacija.KorisnikId != request.KorisnikId)
        {
            throw new BusinessRuleException("Ne možete otkazati tuđu rezervaciju.");
        }

        if (rezervacija.Status != StatusRezervacije.Rezervisano)
        {
            throw new BusinessRuleException("Ova rezervacija se ne može otkazati (nije aktivna).");
        }

        if (rezervacija.Cas is not null && rezervacija.Cas.Termin <= DateTime.UtcNow)
        {
            throw new BusinessRuleException("Ne možete otkazati rezervaciju za čas koji je već počeo.");
        }

        rezervacija.Status = StatusRezervacije.Otkazano;
        _uow.Rezervacije.Update(rezervacija);

        // Vraćamo termin u fond preostalih termina članarine, isto kao kod otkazivanja čitavog časa.
        var clanarina = await _uow.Clanarine.GetByIdAsync(rezervacija.ClanarinaId);
        if (clanarina?.BrojPreostalihTermina is not null)
        {
            clanarina.BrojPreostalihTermina++;
            _uow.Clanarine.Update(clanarina);
        }

        await _uow.SaveChangesAsync();
    }
}
