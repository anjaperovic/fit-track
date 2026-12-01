using FluentValidation;

namespace FitTrack.Application.Features.Rezervacije.Commands.RezervisiTermin;

public class RezervisiTerminCommandValidator : AbstractValidator<RezervisiTerminCommand>
{
    public RezervisiTerminCommandValidator()
    {
        RuleFor(x => x.CasId).GreaterThan(0);
        RuleFor(x => x.KorisnikId).NotEmpty();
    }
}
