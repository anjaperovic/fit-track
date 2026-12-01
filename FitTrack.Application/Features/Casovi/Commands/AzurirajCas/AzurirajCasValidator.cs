using FluentValidation;

namespace FitTrack.Application.Features.Casovi.Commands.AzurirajCas;

public class AzurirajCasCommandValidator : AbstractValidator<AzurirajCasCommand>
{
    public AzurirajCasCommandValidator()
    {
        RuleFor(x => x.Naziv).NotEmpty().MaximumLength(150);
        RuleFor(x => x.TrenerId).GreaterThan(0);
        RuleFor(x => x.TrajanjeMinuta).InclusiveBetween(15, 240);
        RuleFor(x => x.Kapacitet).GreaterThan(0);
    }
}
