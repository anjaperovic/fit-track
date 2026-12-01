using FitTrack.Application.Common.Dtos;
using FitTrack.Domain.Repositories;
using MediatR;

namespace FitTrack.Application.Features.Treneri.Queries.GetSviTreneri;

public class GetSviTreneriQueryHandler : IRequestHandler<GetSviTreneriQuery, List<TrenerDto>>
{
    private readonly IUnitOfWork _uow;

    public GetSviTreneriQueryHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<List<TrenerDto>> Handle(GetSviTreneriQuery request, CancellationToken cancellationToken)
    {
        var treneri = await _uow.Treneri.GetAllAsync();

        return treneri
            .Select(t => new TrenerDto(t.Id, t.Ime, t.Prezime, t.Specijalnost, t.Biografija))
            .ToList();
    }
}
