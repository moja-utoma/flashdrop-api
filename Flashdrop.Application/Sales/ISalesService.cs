using Flashdrop.Application.Sales.DTOs.Requests;
using Flashdrop.Application.Sales.DTOs.Responses;
using Flashdrop.Domain.Common;

namespace Flashdrop.Application.Sales;

public interface ISalesService
{
    Task<IEnumerable<SaleForListDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Result<SaleDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Guid> CreateAsync(CreateSaleRequest request, CancellationToken cancellationToken = default);
    Task<Result> UpdateAsync(Guid id, UpdateSaleRequest request, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
