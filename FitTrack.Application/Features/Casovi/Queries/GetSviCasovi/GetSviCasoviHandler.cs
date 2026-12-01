using FitTrack.Application.Common.Dtos;
using FitTrack.Domain.Repositories;
using MediatR;

namespace FitTrack.Application.Features.Casovi.Queries.GetSviCasovi;

public class GetSviCasoviQueryHandler : IRequestHandler<GetSviCasoviQuery, List<CasDto>>
{
    private readonly IUnitOfWork _uow;

    public GetSviCasoviQueryHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<List<CasDto>> Handle(GetSviCasoviQuery request, CancellationToken cancellationToken)
    {
        var casovi = await _uow.Casovi.GetAllWithDetailsAsync();

        return casovi
            .Select(c => new CasDto(
                c.Id, c.Naziv, c.Opis, c.TrenerId,
                c.Trener is not null ? $"{c.Trener.Ime} {c.Trener.Prezime}" : "",
                c.Trener?.Specijalnost ?? "",
                c.Termin, c.TrajanjeMinuta, c.Kapacitet, c.BrojSlobodnihMesta, c.Status.ToString()))
            .ToList();
    }
}
