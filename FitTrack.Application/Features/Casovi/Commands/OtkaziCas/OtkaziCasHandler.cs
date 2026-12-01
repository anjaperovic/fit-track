using FitTrack.Application.Common.Exceptions;
using FitTrack.Domain.Enums;
using FitTrack.Domain.Repositories;
using MediatR;

namespace FitTrack.Application.Features.Casovi.Commands.OtkaziCas;

public class OtkaziCasCommandHandler : IRequestHandler<OtkaziCasCommand>
{
    private readonly IUnitOfWork _uow;

    public OtkaziCasCommandHandler(IUnitOfWork uow) => _uow = uow;

    public async Task Handle(OtkaziCasCommand request, CancellationToken cancellationToken)
    {
        var cas = await _uow.Casovi.GetByIdWithDetailsAsync(request.CasId)
            ?? throw new NotFoundException(nameof(Domain.Entities.Cas), request.CasId);

        if (cas.Status == StatusCasa.Otkazan)
        {
            throw new BusinessRuleException("Čas je već otkazan.");
        }

        if (cas.Status == StatusCasa.Odrzan)
        {
            throw new BusinessRuleException("Čas je već održan, ne može se otkazati.");
        }

        cas.Status = StatusCasa.Otkazan;

        foreach (var rezervacija in cas.Rezervacije.Where(r => r.Status == StatusRezervacije.Rezervisano))
        {
            rezervacija.Status = StatusRezervacije.Otkazano;

            var clanarina = await _uow.Clanarine.GetByIdAsync(rezervacija.ClanarinaId);
            if (clanarina?.BrojPreostalihTermina is not null)
            {
                clanarina.BrojPreostalihTermina++;
                _uow.Clanarine.Update(clanarina);
            }
        }

        _uow.Casovi.Update(cas);
        await _uow.SaveChangesAsync();
    }
}
