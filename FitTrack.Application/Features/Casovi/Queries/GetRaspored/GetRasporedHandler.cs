using FitTrack.Application.Common.Dtos;
using FitTrack.Domain.Repositories;
using MediatR;

namespace FitTrack.Application.Features.Casovi.Queries.GetRaspored;

public class GetRasporedQueryHandler : IRequestHandler<GetRasporedQuery, List<CasDto>>
{
    private readonly IUnitOfWork _uow;

    public GetRasporedQueryHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<List<CasDto>> Handle(GetRasporedQuery request, CancellationToken cancellationToken)
    {
        var casovi = await _uow.Casovi.GetAllWithDetailsAsync();

        return casovi
            .Where(c => c.Termin > DateTime.UtcNow)
            .Select(c => new CasDto(
                c.Id, c.Naziv, c.Opis, c.TrenerId,
                c.Trener is not null ? $"{c.Trener.Ime} {c.Trener.Prezime}" : "",
                c.Trener?.Specijalnost ?? "",
                c.Termin, c.TrajanjeMinuta, c.Kapacitet, c.BrojSlobodnihMesta, c.Status.ToString()))
            .ToList();
    }
}
