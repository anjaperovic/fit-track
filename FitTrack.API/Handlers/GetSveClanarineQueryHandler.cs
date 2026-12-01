using FitTrack.Application.Common.Dtos;
using FitTrack.Domain.Repositories;
using FitTrack.Infrastructure.Identity;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace FitTrack.API.Handlers;

public class GetSveClanarineQueryHandler : IRequestHandler<GetSveClanarineQuery, List<AdminClanarinaDto>>
{
    private readonly IUnitOfWork _uow;
    private readonly UserManager<Korisnik> _userManager;

    public GetSveClanarineQueryHandler(IUnitOfWork uow, UserManager<Korisnik> userManager)
    {
        _uow = uow;
        _userManager = userManager;
    }

    public async Task<List<AdminClanarinaDto>> Handle(GetSveClanarineQuery request, CancellationToken cancellationToken)
    {
        var clanarine = await _uow.Clanarine.GetAllWithDetailsAsync();

        var korisnikIds = clanarine.Select(c => c.KorisnikId).Distinct().ToList();
        var korisnici = _userManager.Users
            .Where(k => korisnikIds.Contains(k.Id))
            .ToDictionary(k => k.Id, k => k);

        return clanarine.Select(c =>
        {
            korisnici.TryGetValue(c.KorisnikId, out var korisnik);

            return new AdminClanarinaDto(
                c.Id,
                c.KorisnikId,
                korisnik is not null ? $"{korisnik.Ime} {korisnik.Prezime}" : "(nepoznat korisnik)",
                korisnik?.Email ?? "",
                c.TipClanarineId,
                c.TipClanarine?.Naziv ?? "",
                c.DatumPocetka,
                c.DatumIsteka,
                c.BrojPreostalihTermina,
                c.Status.ToString(),
                c.AutoObnavljanje);
        }).ToList();
    }
}
