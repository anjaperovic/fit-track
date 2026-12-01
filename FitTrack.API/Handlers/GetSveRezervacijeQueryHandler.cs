using FitTrack.Application.Common.Dtos;
using FitTrack.Domain.Repositories;
using FitTrack.Infrastructure.Identity;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace FitTrack.API.Handlers;

public class GetSveRezervacijeQueryHandler : IRequestHandler<GetSveRezervacijeQuery, List<AdminRezervacijaDto>>
{
    private readonly IUnitOfWork _uow;
    private readonly UserManager<Korisnik> _userManager;

    public GetSveRezervacijeQueryHandler(IUnitOfWork uow, UserManager<Korisnik> userManager)
    {
        _uow = uow;
        _userManager = userManager;
    }

    public async Task<List<AdminRezervacijaDto>> Handle(GetSveRezervacijeQuery request, CancellationToken cancellationToken)
    {
        var rezervacije = await _uow.Rezervacije.GetAllWithDetailsAsync();

        var korisnikIds = rezervacije.Select(r => r.KorisnikId).Distinct().ToList();
        var korisnici = _userManager.Users
            .Where(k => korisnikIds.Contains(k.Id))
            .ToDictionary(k => k.Id, k => k);

        return rezervacije.Select(r =>
        {
            korisnici.TryGetValue(r.KorisnikId, out var korisnik);

            return new AdminRezervacijaDto(
                r.Id,
                r.KorisnikId,
                korisnik is not null ? $"{korisnik.Ime} {korisnik.Prezime}" : "(nepoznat korisnik)",
                korisnik?.Email ?? "",
                r.CasId,
                r.Cas?.Naziv ?? "",
                r.Cas?.Termin ?? default,
                r.Cas?.Trener is not null ? $"{r.Cas.Trener.Ime} {r.Cas.Trener.Prezime}" : "",
                r.DatumRezervacije,
                r.Status.ToString());
        }).ToList();
    }
}
