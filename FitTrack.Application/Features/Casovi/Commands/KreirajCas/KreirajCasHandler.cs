using FitTrack.Application.Common.Dtos;
using FitTrack.Application.Common.Exceptions;
using FitTrack.Domain.Entities;
using FitTrack.Domain.Repositories;
using MediatR;

namespace FitTrack.Application.Features.Casovi.Commands.KreirajCas;

public class KreirajCasCommandHandler : IRequestHandler<KreirajCasCommand, CasDto>
{
    private readonly IUnitOfWork _uow;

    public KreirajCasCommandHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<CasDto> Handle(KreirajCasCommand request, CancellationToken cancellationToken)
    {
        var trener = await _uow.Treneri.GetByIdAsync(request.TrenerId)
            ?? throw new NotFoundException(nameof(Trener), request.TrenerId);

        var cas = new Cas
        {
            Naziv = request.Naziv,
            Opis = request.Opis,
            TrenerId = request.TrenerId,
            Termin = request.Termin,
            TrajanjeMinuta = request.TrajanjeMinuta,
            Kapacitet = request.Kapacitet
        };

        await _uow.Casovi.AddAsync(cas);
        await _uow.SaveChangesAsync();

        return new CasDto(
            cas.Id, cas.Naziv, cas.Opis, cas.TrenerId, $"{trener.Ime} {trener.Prezime}", trener.Specijalnost,
            cas.Termin, cas.TrajanjeMinuta, cas.Kapacitet, cas.Kapacitet, cas.Status.ToString());
    }
}
