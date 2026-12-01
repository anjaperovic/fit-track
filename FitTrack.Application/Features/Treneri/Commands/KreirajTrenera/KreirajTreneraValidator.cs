using FluentValidation;

namespace FitTrack.Application.Features.Treneri.Commands.KreirajTrenera;

public class KreirajTreneraCommandValidator : AbstractValidator<KreirajTreneraCommand>
{
    public KreirajTreneraCommandValidator()
    {
        RuleFor(x => x.Ime).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Prezime).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Specijalnost).NotEmpty().MaximumLength(150);
    }
}
