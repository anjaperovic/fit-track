using FitTrack.Application.Common.Exceptions;
using FitTrack.Domain.Repositories;
using MediatR;

namespace FitTrack.Application.Features.TipoviClanarina.Commands.AzurirajTip;

public class AzurirajTipCommandHandler : IRequestHandler<AzurirajTipCommand>
{
    private readonly IUnitOfWork _uow;

    public AzurirajTipCommandHandler(IUnitOfWork uow) => _uow = uow;

    public async Task Handle(AzurirajTipCommand request, CancellationToken cancellationToken)
    {
        var tip = await _uow.TipoviClanarina.GetByIdAsync(request.Id)
            ?? throw new NotFoundException(nameof(Domain.Entities.TipClanarine), request.Id);

        tip.Naziv = request.Naziv;
        tip.Opis = request.Opis;
        tip.Cena = request.Cena;
        tip.TrajanjeDana = request.TrajanjeDana;
        tip.BrojTermina = request.BrojTermina;

        _uow.TipoviClanarina.Update(tip);
        await _uow.SaveChangesAsync();
    }
}
