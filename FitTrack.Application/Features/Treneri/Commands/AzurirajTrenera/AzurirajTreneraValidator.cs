using FluentValidation;

namespace FitTrack.Application.Features.Treneri.Commands.AzurirajTrenera;

public class AzurirajTreneraCommandValidator : AbstractValidator<AzurirajTreneraCommand>
{
    public AzurirajTreneraCommandValidator()
    {
        RuleFor(x => x.Ime).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Prezime).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Specijalnost).NotEmpty().MaximumLength(150);
    }
}
