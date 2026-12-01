using FitTrack.Application.Common.Dtos;
using FitTrack.Domain.Entities;
using FitTrack.Domain.Repositories;
using MediatR;

namespace FitTrack.Application.Features.TipoviClanarina.Commands.KreirajTip;

public class KreirajTipCommandHandler : IRequestHandler<KreirajTipCommand, TipClanarineDto>
{
    private readonly IUnitOfWork _uow;

    public KreirajTipCommandHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<TipClanarineDto> Handle(KreirajTipCommand request, CancellationToken cancellationToken)
    {
        var tip = new TipClanarine
        {
            Naziv = request.Naziv,
            Opis = request.Opis,
            Cena = request.Cena,
            TrajanjeDana = request.TrajanjeDana,
            BrojTermina = request.BrojTermina
        };

        await _uow.TipoviClanarina.AddAsync(tip);
        await _uow.SaveChangesAsync();

        return new TipClanarineDto(tip.Id, tip.Naziv, tip.Opis, tip.Cena, tip.TrajanjeDana, tip.BrojTermina);
    }
}
