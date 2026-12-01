using FitTrack.Application.Common.Dtos;
using FitTrack.Domain.Repositories;
using MediatR;

namespace FitTrack.Application.Features.Clanarine.Queries.GetMojeClanarine;

public class GetMojeClanarineQueryHandler : IRequestHandler<GetMojeClanarineQuery, List<ClanarinaDto>>
{
    private readonly IUnitOfWork _uow;

    public GetMojeClanarineQueryHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<List<ClanarinaDto>> Handle(GetMojeClanarineQuery request, CancellationToken cancellationToken)
    {
        var clanarine = await _uow.Clanarine.GetByKorisnikIdAsync(request.KorisnikId);

        return clanarine
            .Select(c => new ClanarinaDto(
                c.Id, c.KorisnikId, c.TipClanarineId, c.TipClanarine?.Naziv ?? "",
                c.DatumPocetka, c.DatumIsteka, c.BrojPreostalihTermina, c.Status.ToString(), c.AutoObnavljanje))
            .ToList();
    }
}
