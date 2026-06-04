using ErrorOr;
using Microsoft.AspNetCore.Mvc;

namespace Gulafshan.API.Extensions;

public static class ResultExtensions
{
    public static IResult ToProblemDetails(this List<Error> errors)
    {
        if (errors.All(e => e.Type == ErrorType.Validation))
        {
            var validationErrors = errors
                .GroupBy(e => e.Code)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(e => e.Description).ToArray());

            return Results.ValidationProblem(validationErrors);
        }

        var first = errors[0];
        var statusCode = first.Type switch
        {
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Forbidden => StatusCodes.Status403Forbidden,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
            _ => StatusCodes.Status400BadRequest
        };

        return Results.Problem(new ProblemDetails
        {
            Status = statusCode,
            Title = first.Code,
            Detail = first.Description
        });
    }
}
