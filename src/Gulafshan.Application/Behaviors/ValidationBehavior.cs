using ErrorOr;
using FluentValidation;
using MediatR;

namespace Gulafshan.Application.Behaviors;

internal sealed class ValidationBehavior<TRequest, TResponse>(
    IEnumerable<IValidator<TRequest>> validators)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
    where TResponse : IErrorOr
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (!validators.Any())
            return await next(cancellationToken);

        var context = new ValidationContext<TRequest>(request);

        var validationErrors = validators
            .Select(v => v.Validate(context))
            .SelectMany(r => r.Errors)
            .Where(f => f is not null)
            .ToList();

        if (validationErrors.Count != 0)
        {
            var errors = validationErrors
                .Select(e => Error.Validation(e.PropertyName, e.ErrorMessage))
                .ToList();

            return (dynamic)errors;
        }

        return await next(cancellationToken);
    }
}
