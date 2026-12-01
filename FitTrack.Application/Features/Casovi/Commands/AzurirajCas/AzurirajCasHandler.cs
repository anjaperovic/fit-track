using FitTrack.Application.Common.Exceptions;
using FitTrack.Domain.Repositories;
using MediatR;

namespace FitTrack.Application.Features.Casovi.Commands.AzurirajCas;

public class AzurirajCasCommandHandler : IRequestHandler<AzurirajCasCommand>
{
    private readonly IUnitOfWork _uow;

    public AzurirajCasCommandHandler(IUnitOfWork uow) => _uow = uow;

    public async Task Handle(AzurirajCasCommand request, CancellationToken cancellationToken)
    {
        var cas = await _uow.Casovi.GetByIdWithDetailsAsync(request.Id)
            ?? throw new NotFoundException(nameof(Domain.Entities.Cas), request.Id);

        if (request.Kapacitet < cas.BrojZauzetihMesta)
        {
            throw new BusinessRuleException(
                $"Kapacitet ne može biti manji od broja već zauzetih mesta ({cas.BrojZauzetihMesta}).");
        }

        var trener = await _uow.Treneri.GetByIdAsync(request.TrenerId)
            ?? throw new NotFoundException(nameof(Domain.Entities.Trener), request.TrenerId);

        cas.Naziv = request.Naziv;
        cas.Opis = request.Opis;
        cas.TrenerId = trener.Id;
        cas.Termin = request.Termin;
        cas.TrajanjeMinuta = request.TrajanjeMinuta;
        cas.Kapacitet = request.Kapacitet;

        _uow.Casovi.Update(cas);
        await _uow.SaveChangesAsync();
    }
}
