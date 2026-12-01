using FitTrack.Application.Common.Exceptions;
using FitTrack.Domain.Repositories;
using MediatR;

namespace FitTrack.Application.Features.Treneri.Commands.AzurirajTrenera;

public class AzurirajTreneraCommandHandler : IRequestHandler<AzurirajTreneraCommand>
{
    private readonly IUnitOfWork _uow;

    public AzurirajTreneraCommandHandler(IUnitOfWork uow) => _uow = uow;

    public async Task Handle(AzurirajTreneraCommand request, CancellationToken cancellationToken)
    {
        var trener = await _uow.Treneri.GetByIdAsync(request.Id)
            ?? throw new NotFoundException(nameof(Domain.Entities.Trener), request.Id);

        trener.Ime = request.Ime;
        trener.Prezime = request.Prezime;
        trener.Specijalnost = request.Specijalnost;
        trener.Biografija = request.Biografija;

        _uow.Treneri.Update(trener);
        await _uow.SaveChangesAsync();
    }
}
