using Flashdrop.Domain.Common;

namespace Flashdrop.Domain.Errors;

public static class SaleErrors
{
    public static Error NotFound(Guid id) =>
        Error.NotFound("Sale.NotFound", $"Sale with id '{id}' was not found.");
}
