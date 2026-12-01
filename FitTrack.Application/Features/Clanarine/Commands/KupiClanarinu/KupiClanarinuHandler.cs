using FitTrack.Application.Common.Dtos;
using FitTrack.Application.Common.Exceptions;
using FitTrack.Domain.Entities;
using FitTrack.Domain.Enums;
using FitTrack.Domain.Repositories;
using MediatR;

namespace FitTrack.Application.Features.Clanarine.Commands.KupiClanarinu;

public class KupiClanarinuCommandHandler : IRequestHandler<KupiClanarinuCommand, ClanarinaDto>
{
    private readonly IUnitOfWork _uow;

    public KupiClanarinuCommandHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<ClanarinaDto> Handle(KupiClanarinuCommand request, CancellationToken cancellationToken)
    {
        var tip = await _uow.TipoviClanarina.GetByIdAsync(request.TipClanarineId)
            ?? throw new NotFoundException(nameof(Domain.Entities.TipClanarine), request.TipClanarineId);

        var postojeca = await _uow.Clanarine.GetAktivnaZaKorisnikaAsync(request.KorisnikId);
        if (postojeca is not null)
        {
            throw new BusinessRuleException(
                "Već imate aktivnu članarinu. Sačekajte da istekne ili je otkažite pre kupovine nove.");
        }

        var sada = DateTime.UtcNow;
        var clanarina = new Domain.Entities.Clanarina
        {
            KorisnikId = request.KorisnikId,
            TipClanarineId = tip.Id,
            DatumPocetka = sada,
            DatumIsteka = sada.AddDays(tip.TrajanjeDana),
            BrojPreostalihTermina = tip.BrojTermina,
            Status = StatusClanarine.Aktivna,
            AutoObnavljanje = request.AutoObnavljanje
        };

        await _uow.Clanarine.AddAsync(clanarina);
        await _uow.SaveChangesAsync();

        return new ClanarinaDto(
            clanarina.Id, clanarina.KorisnikId, clanarina.TipClanarineId, tip.Naziv,
            clanarina.DatumPocetka, clanarina.DatumIsteka, clanarina.BrojPreostalihTermina,
            clanarina.Status.ToString(), clanarina.AutoObnavljanje);
    }
}
