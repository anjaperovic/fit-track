using FitTrack.Application.Common.Dtos;
using FitTrack.Application.Common.Exceptions;
using FitTrack.Domain.Entities;
using FitTrack.Domain.Enums;
using FitTrack.Domain.Repositories;
using MediatR;

namespace FitTrack.Application.Features.Rezervacije.Commands.RezervisiTermin;

public class RezervisiTerminCommandHandler : IRequestHandler<RezervisiTerminCommand, RezervacijaDto>
{
    private readonly IUnitOfWork _uow;

    public RezervisiTerminCommandHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<RezervacijaDto> Handle(RezervisiTerminCommand request, CancellationToken cancellationToken)
    {
        var cas = await _uow.Casovi.GetByIdWithDetailsAsync(request.CasId)
            ?? throw new NotFoundException(nameof(Cas), request.CasId);

        if (cas.Status != StatusCasa.Zakazan)
        {
            throw new BusinessRuleException("Ovaj čas nije moguće rezervisati (otkazan je ili je već održan).");
        }

        if (cas.Termin <= DateTime.UtcNow)
        {
            throw new BusinessRuleException("Ne možete rezervisati čas koji je već prošao.");
        }

        if (cas.BrojSlobodnihMesta <= 0)
        {
            throw new BusinessRuleException("Čas je popunjen. Nema slobodnih mesta.");
        }

        if (await _uow.Rezervacije.PostojiAktivnaRezervacijaAsync(request.KorisnikId, request.CasId))
        {
            throw new BusinessRuleException("Već imate rezervaciju za ovaj čas.");
        }

        var clanarina = await _uow.Clanarine.GetAktivnaZaKorisnikaAsync(request.KorisnikId)
            ?? throw new BusinessRuleException("Nemate aktivnu članarinu. Kupite članarinu pre rezervacije časa.");

        if (clanarina.BrojPreostalihTermina is not null && clanarina.BrojPreostalihTermina <= 0)
        {
            throw new BusinessRuleException("Iskoristili ste sve termine uključene u vašu članarinu.");
        }

        var rezervacija = new Domain.Entities.Rezervacija
        {
            CasId = request.CasId,
            KorisnikId = request.KorisnikId,
            ClanarinaId = clanarina.Id,
            DatumRezervacije = DateTime.UtcNow,
            Status = StatusRezervacije.Rezervisano
        };

        await _uow.Rezervacije.AddAsync(rezervacija);

        if (clanarina.BrojPreostalihTermina is not null)
        {
            clanarina.BrojPreostalihTermina--;
            _uow.Clanarine.Update(clanarina);
        }

        await _uow.SaveChangesAsync();

        return new RezervacijaDto(
            rezervacija.Id, cas.Id, cas.Naziv, cas.Termin,
            cas.Trener is not null ? $"{cas.Trener.Ime} {cas.Trener.Prezime}" : "",
            rezervacija.DatumRezervacije, rezervacija.Status.ToString());
    }
}
