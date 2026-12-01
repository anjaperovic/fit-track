using FitTrack.Application.Common.Exceptions;
using FitTrack.Domain.Repositories;
using MediatR;

namespace FitTrack.Application.Features.TipoviClanarina.Commands.ObrisiTip;

public class ObrisiTipCommandHandler : IRequestHandler<ObrisiTipCommand>
{
    private readonly IUnitOfWork _uow;

    public ObrisiTipCommandHandler(IUnitOfWork uow) => _uow = uow;

    public async Task Handle(ObrisiTipCommand request, CancellationToken cancellationToken)
    {
        var tip = await _uow.TipoviClanarina.GetByIdAsync(request.Id)
            ?? throw new NotFoundException(nameof(Domain.Entities.TipClanarine), request.Id);

        if (await _uow.TipoviClanarina.PostojiKupljenaClanarinaAsync(request.Id))
        {
            throw new BusinessRuleException(
                "Tip članarine se ne može obrisati jer postoje kupljene članarine tog tipa.");
        }

        _uow.TipoviClanarina.Remove(tip);
        await _uow.SaveChangesAsync();
    }
}
