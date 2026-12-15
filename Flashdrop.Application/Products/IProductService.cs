using Flashdrop.Application.Products.DTOs.Requests;
using Flashdrop.Application.Products.DTOs.Response;
using Flashdrop.Domain.Common;

namespace Flashdrop.Application.Products;

public interface IProductService
{
    Task<IEnumerable<ProductForListDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Result<ProductDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task CreateAsync(CreateProductRequest productDto, CancellationToken cancellationToken = default);
    Task<Result> UpdateAsync(Guid id, UpdateProductRequest productDto, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
