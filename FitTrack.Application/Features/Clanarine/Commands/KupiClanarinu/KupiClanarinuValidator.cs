using FluentValidation;

namespace FitTrack.Application.Features.Clanarine.Commands.KupiClanarinu;

public class KupiClanarinuCommandValidator : AbstractValidator<KupiClanarinuCommand>
{
    public KupiClanarinuCommandValidator()
    {
        RuleFor(x => x.KorisnikId).NotEmpty();
        RuleFor(x => x.TipClanarineId).GreaterThan(0);
    }
}
