using FitTrack.Application.Common.Dtos;
using FitTrack.Domain.Repositories;
using MediatR;

namespace FitTrack.Application.Features.Rezervacije.Queries.GetMojeRezervacije;

public class GetMojeRezervacijeQueryHandler : IRequestHandler<GetMojeRezervacijeQuery, List<RezervacijaDto>>
{
    private readonly IUnitOfWork _uow;

    public GetMojeRezervacijeQueryHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<List<RezervacijaDto>> Handle(GetMojeRezervacijeQuery request, CancellationToken cancellationToken)
    {
        var rezervacije = await _uow.Rezervacije.GetByKorisnikIdAsync(request.KorisnikId);

        return rezervacije
            .Select(r => new RezervacijaDto(
                r.Id, r.CasId, r.Cas?.Naziv ?? "", r.Cas?.Termin ?? default,
                r.Cas?.Trener is not null ? $"{r.Cas.Trener.Ime} {r.Cas.Trener.Prezime}" : "",
                r.DatumRezervacije, r.Status.ToString()))
            .ToList();
    }
}
