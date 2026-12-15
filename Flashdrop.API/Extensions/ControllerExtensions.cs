using Flashdrop.Domain.Common;
using Microsoft.AspNetCore.Mvc;

namespace Flashdrop.API.Extensions;

public static class ControllerExtensions
{
    /// <summary>
    /// Translates an expected failure into a problem-details response.
    /// This is the only place that maps error types to HTTP status codes.
    /// </summary>
    public static ObjectResult ProblemDetails(this ControllerBase controller, Error error)
    {
        var (statusCode, title) = error.Type switch
        {
            ErrorType.NotFound => (StatusCodes.Status404NotFound, "Resource not found"),
            ErrorType.Validation => (StatusCodes.Status400BadRequest, "Validation failed"),
            ErrorType.Conflict => (StatusCodes.Status409Conflict, "Conflict"),
            _ => throw new ArgumentOutOfRangeException(nameof(error), error.Type, "Error type has no HTTP mapping.")
        };

        return controller.Problem(
            detail: error.Message,
            instance: controller.HttpContext.Request.Path,
            statusCode: statusCode,
            title: title,
            extensions: new Dictionary<string, object?> { ["code"] = error.Code });
    }
}
