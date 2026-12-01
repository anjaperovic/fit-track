using FitTrack.Application.Common.Dtos;
using FitTrack.Domain.Repositories;
using MediatR;

namespace FitTrack.Application.Features.TipoviClanarina.Queries.GetSviTipovi;

public class GetSviTipoviQueryHandler : IRequestHandler<GetSviTipoviQuery, List<TipClanarineDto>>
{
    private readonly IUnitOfWork _uow;

    public GetSviTipoviQueryHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<List<TipClanarineDto>> Handle(GetSviTipoviQuery request, CancellationToken cancellationToken)
    {
        var tipovi = await _uow.TipoviClanarina.GetAllAsync();

        return tipovi
            .Select(t => new TipClanarineDto(t.Id, t.Naziv, t.Opis, t.Cena, t.TrajanjeDana, t.BrojTermina))
            .ToList();
    }
}
