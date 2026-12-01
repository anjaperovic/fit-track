using FitTrack.Application.Common.Exceptions;
using FitTrack.Domain.Repositories;
using MediatR;

namespace FitTrack.Application.Features.Treneri.Commands.ObrisiTrenera;

public class ObrisiTreneraCommandHandler : IRequestHandler<ObrisiTreneraCommand>
{
    private readonly IUnitOfWork _uow;

    public ObrisiTreneraCommandHandler(IUnitOfWork uow) => _uow = uow;

    public async Task Handle(ObrisiTreneraCommand request, CancellationToken cancellationToken)
    {
        var trener = await _uow.Treneri.GetByIdAsync(request.Id)
            ?? throw new NotFoundException(nameof(Domain.Entities.Trener), request.Id);

        if (await _uow.Treneri.ImaZakazaneCasoveAsync(request.Id))
        {
            throw new BusinessRuleException(
                "Trener se ne može obrisati dok ima zakazane časove. Otkažite ili premestite časove pre brisanja.");
        }

        _uow.Treneri.Remove(trener);
        await _uow.SaveChangesAsync();
    }
}
