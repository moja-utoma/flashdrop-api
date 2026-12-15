using Flashdrop.Domain.Common;

namespace Flashdrop.Domain.Errors;

public static class ProductErrors
{
    public static Error NotFound(Guid id) =>
        Error.NotFound("Product.NotFound", $"Product with id '{id}' was not found.");
}
