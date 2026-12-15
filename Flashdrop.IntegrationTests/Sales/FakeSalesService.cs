using Flashdrop.Application.Sales;
using Flashdrop.Application.Sales.DTOs.Requests;
using Flashdrop.Application.Sales.DTOs.Responses;
using Flashdrop.Domain.Common;

namespace Flashdrop.IntegrationTests.Sales;

public class FakeSalesService : ISalesService
{
    public IEnumerable<SaleForListDto> Sales { get; set; } = [];
    public SaleDto Sale { get; set; } = new();
    public Guid CreatedId { get; set; } = Guid.NewGuid();
    public Error? ErrorToReturn { get; set; }
    public Exception? ExceptionToThrow { get; set; }

    public void Reset()
    {
        Sales = [];
        Sale = new SaleDto();
        CreatedId = Guid.NewGuid();
        ErrorToReturn = null;
        ExceptionToThrow = null;
    }

    public Task<IEnumerable<SaleForListDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        ThrowIfConfigured();
        return Task.FromResult(Sales);
    }

    public Task<Result<SaleDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        ThrowIfConfigured();
        return Task.FromResult(ErrorToReturn is null
            ? Result.Success(Sale)
            : Result.Failure<SaleDto>(ErrorToReturn));
    }

    public Task<Guid> CreateAsync(CreateSaleRequest request, CancellationToken cancellationToken = default)
    {
        ThrowIfConfigured();
        return Task.FromResult(CreatedId);
    }

    public Task<Result> UpdateAsync(Guid id, UpdateSaleRequest request, CancellationToken cancellationToken = default)
    {
        ThrowIfConfigured();
        return Task.FromResult(CreateResult());
    }

    public Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        ThrowIfConfigured();
        return Task.FromResult(CreateResult());
    }

    private Result CreateResult() =>
        ErrorToReturn is null ? Result.Success() : Result.Failure(ErrorToReturn);

    private void ThrowIfConfigured()
    {
        if (ExceptionToThrow is not null)
        {
            throw ExceptionToThrow;
        }
    }
}
