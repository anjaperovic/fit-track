using FluentValidation;

namespace FitTrack.Application.Features.Casovi.Commands.KreirajCas;

public class KreirajCasCommandValidator : AbstractValidator<KreirajCasCommand>
{
    public KreirajCasCommandValidator()
    {
        RuleFor(x => x.Naziv).NotEmpty().MaximumLength(150);
        RuleFor(x => x.TrenerId).GreaterThan(0);
        RuleFor(x => x.Termin).GreaterThan(DateTime.UtcNow).WithMessage("Termin časa mora biti u budućnosti.");
        RuleFor(x => x.TrajanjeMinuta).InclusiveBetween(15, 240);
        RuleFor(x => x.Kapacitet).GreaterThan(0);
    }
}
