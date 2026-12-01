using FitTrack.Application.Common.Exceptions;
using FitTrack.Domain.Repositories;
using MediatR;

namespace FitTrack.Application.Features.Clanarine.Commands.PromeniAutoObnavljanje;

public class PromeniAutoObnavljanjeCommandHandler : IRequestHandler<PromeniAutoObnavljanjeCommand>
{
    private readonly IUnitOfWork _uow;

    public PromeniAutoObnavljanjeCommandHandler(IUnitOfWork uow) => _uow = uow;

    public async Task Handle(PromeniAutoObnavljanjeCommand request, CancellationToken cancellationToken)
    {
        var clanarina = await _uow.Clanarine.GetByIdAsync(request.ClanarinaId)
            ?? throw new NotFoundException(nameof(Domain.Entities.Clanarina), request.ClanarinaId);

        if (clanarina.KorisnikId != request.KorisnikId)
        {
            throw new BusinessRuleException("Ne možete menjati tuđu članarinu.");
        }

        clanarina.AutoObnavljanje = request.AutoObnavljanje;
        _uow.Clanarine.Update(clanarina);
        await _uow.SaveChangesAsync();
    }
}
