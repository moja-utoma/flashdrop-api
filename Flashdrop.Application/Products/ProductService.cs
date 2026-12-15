using AutoMapper;
using AutoMapper.QueryableExtensions;
using Flashdrop.Application.Interfaces.Repositories;
using Flashdrop.Application.Products.DTOs.Requests;
using Flashdrop.Application.Products.DTOs.Response;
using Flashdrop.Domain.Common;
using Flashdrop.Domain.Entities;
using Flashdrop.Domain.Errors;

namespace Flashdrop.Application.Products;

public class ProductService
    (IUnitOfWork unitOfWork,
    IRepository<Product> productRepository,
    IMapper mapper,
    IDefaultEntitiesProvider defaultEntities) : IProductService
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly IRepository<Product> _productRepository = productRepository;
    private readonly IMapper _mapper = mapper;
    private readonly IDefaultEntitiesProvider _defaultEntities = defaultEntities;

    public async Task<IEnumerable<ProductForListDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var products = _productRepository.GetAll()
            .ProjectTo<ProductForListDto>(_mapper.ConfigurationProvider)
            .ToList();
        return products;
    }

    public async Task<Result<ProductDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var product = await _productRepository.GetByIdAsync(id, cancellationToken);
        if (product is null)
            return Result.Failure<ProductDto>(ProductErrors.NotFound(id));

        return Result.Success(_mapper.Map<ProductDto>(product));
    }

    public async Task CreateAsync(CreateProductRequest productDto, CancellationToken cancellationToken = default)
    {
        var product = _mapper.Map<Product>(productDto);
        product.ImageUrl = "https://via.placeholder.com/150";
        product.CreatedAt = DateTimeOffset.UtcNow;
        product.Seller = await _defaultEntities.GetDefaultSellerAsync(cancellationToken);

        await _productRepository.CreateAsync(product, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<Result> UpdateAsync(Guid id, UpdateProductRequest productDto, CancellationToken cancellationToken = default)
    {
        var product = await _productRepository.GetByIdAsync(id, cancellationToken);
        if (product is null)
            return Result.Failure(ProductErrors.NotFound(id));

        _mapper.Map(productDto, product);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var product = await _productRepository.GetByIdAsync(id, cancellationToken);
        if (product is null)
            return Result.Failure(ProductErrors.NotFound(id));

        _productRepository.Delete(product, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
