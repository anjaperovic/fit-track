using FitTrack.Application.Common.Dtos;
using FitTrack.Domain.Entities;
using FitTrack.Domain.Repositories;
using MediatR;

namespace FitTrack.Application.Features.Treneri.Commands.KreirajTrenera;

public class KreirajTreneraCommandHandler : IRequestHandler<KreirajTreneraCommand, TrenerDto>
{
    private readonly IUnitOfWork _uow;

    public KreirajTreneraCommandHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<TrenerDto> Handle(KreirajTreneraCommand request, CancellationToken cancellationToken)
    {
        var trener = new Trener
        {
            Ime = request.Ime,
            Prezime = request.Prezime,
            Specijalnost = request.Specijalnost,
            Biografija = request.Biografija
        };

        await _uow.Treneri.AddAsync(trener);
        await _uow.SaveChangesAsync();

        return new TrenerDto(trener.Id, trener.Ime, trener.Prezime, trener.Specijalnost, trener.Biografija);
    }
}
