using FluentValidation;

namespace FitTrack.Application.Features.TipoviClanarina.Commands.KreirajTip;

public class KreirajTipCommandValidator : AbstractValidator<KreirajTipCommand>
{
    public KreirajTipCommandValidator()
    {
        RuleFor(x => x.Naziv).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Cena).GreaterThan(0);
        RuleFor(x => x.TrajanjeDana).GreaterThan(0);
        RuleFor(x => x.BrojTermina).GreaterThan(0).When(x => x.BrojTermina.HasValue);
    }
}
