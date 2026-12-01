using FluentValidation;
using MediatR;

namespace FitTrack.Application.Common.Behaviors;


// MediatR pipeline behavior koje automatski pokreće sve registrovane FluentValidation validatore nad svakim Command/Query pre nego što zahtev stigne do svog handlera.


public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
    {
        _validators = validators;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (!_validators.Any())
        {
            return await next();
        }

        var context = new ValidationContext<TRequest>(request);

        var greske = _validators
            .Select(v => v.Validate(context))
            .SelectMany(rezultat => rezultat.Errors)
            .Where(e => e is not null)
            .ToList();

        if (greske.Count > 0)
        {
            throw new ValidationException(greske);
        }

        return await next();
    }
}
