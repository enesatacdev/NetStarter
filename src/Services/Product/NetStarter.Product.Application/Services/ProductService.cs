using Microsoft.EntityFrameworkCore;
using NetStarter.FeatureFlags.Interfaces;
using NetStarter.Product.Application.DTOs;
using NetStarter.Product.Domain.Entities;
using NetStarter.Product.Infrastructure.Elasticsearch;
using NetStarter.Product.Infrastructure.Repositories;
using NetStarter.Shared.Exceptions;
using NetStarter.Shared.Interfaces;
using NetStarter.Shared.Models;

using NetStarter.Product.Application.Interfaces;

namespace NetStarter.Product.Application.Services;

public class ProductService : IProductService
{
    private readonly IRepository<ProductEntity> _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IProductSearchService? _searchService;
    private readonly IFeatureFlagService _featureFlagService;

    public ProductService(
        IRepository<ProductEntity> repository,
        IUnitOfWork unitOfWork,
        IFeatureFlagService featureFlagService,
        IProductSearchService? searchService = null)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _featureFlagService = featureFlagService;
        _searchService = searchService;
    }

    public async Task<Result<PaginatedResult<ProductDto>>> GetAllAsync(PaginationQuery query)
    {
        var queryable = _repository.Query();

        if (!string.IsNullOrEmpty(query.SearchTerm))
            queryable = queryable.Where(p => p.Name.Contains(query.SearchTerm) || p.Description.Contains(query.SearchTerm));

        var totalCount = await queryable.CountAsync();
        var items = await queryable
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(p => MapToDto(p))
            .ToListAsync();

        return Result<PaginatedResult<ProductDto>>.Success(new PaginatedResult<ProductDto>
        {
            Items = items,
            PageNumber = query.PageNumber,
            PageSize = query.PageSize,
            TotalCount = totalCount
        });
    }

    public async Task<Result<ProductDto>> GetByIdAsync(Guid id)
    {
        var product = await _repository.GetByIdAsync(id);
        if (product == null) throw new NotFoundException("Product", id);
        return Result<ProductDto>.Success(MapToDto(product));
    }

    public async Task<Result<ProductDto>> CreateAsync(CreateProductRequest request)
    {
        var product = new ProductEntity
        {
            Name = request.Name,
            Description = request.Description,
            Price = request.Price,
            StockQuantity = request.StockQuantity,
            Category = request.Category,
            ImageUrl = request.ImageUrl
        };

        await _repository.AddAsync(product);
        await _unitOfWork.SaveChangesAsync();

        // Index to Elasticsearch if enabled
        if (_searchService != null && await _featureFlagService.IsEnabledAsync("enable-elasticsearch-search"))
            await _searchService.IndexProductAsync(product);

        return Result<ProductDto>.Success(MapToDto(product), 201);
    }

    public async Task<Result<ProductDto>> UpdateAsync(Guid id, UpdateProductRequest request)
    {
        var product = await _repository.GetByIdAsync(id);
        if (product == null) throw new NotFoundException("Product", id);

        product.Name = request.Name;
        product.Description = request.Description;
        product.Price = request.Price;
        product.StockQuantity = request.StockQuantity;
        product.Category = request.Category;
        product.ImageUrl = request.ImageUrl;

        _repository.Update(product);
        await _unitOfWork.SaveChangesAsync();

        if (_searchService != null && await _featureFlagService.IsEnabledAsync("enable-elasticsearch-search"))
            await _searchService.IndexProductAsync(product);

        return Result<ProductDto>.Success(MapToDto(product));
    }

    public async Task<Result> DeleteAsync(Guid id)
    {
        var product = await _repository.GetByIdAsync(id);
        if (product == null) throw new NotFoundException("Product", id);

        _repository.SoftDelete(product);
        await _unitOfWork.SaveChangesAsync();

        if (_searchService != null && await _featureFlagService.IsEnabledAsync("enable-elasticsearch-search"))
            await _searchService.DeleteProductFromIndexAsync(id);

        return Result.Success(204);
    }

    public async Task<Result<IEnumerable<ProductDto>>> SearchAsync(string query, int page, int pageSize)
    {
        if (_searchService != null && await _featureFlagService.IsEnabledAsync("enable-elasticsearch-search"))
        {
            var results = await _searchService.SearchAsync(query, page, pageSize);
            return Result<IEnumerable<ProductDto>>.Success(results.Select(MapToDto));
        }

        // Fallback: EF Core LIKE query
        var products = await _repository.Query()
            .Where(p => p.Name.Contains(query) || p.Description.Contains(query) || p.Category.Contains(query))
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return Result<IEnumerable<ProductDto>>.Success(products.Select(MapToDto));
    }

    private static ProductDto MapToDto(ProductEntity p) => new()
    {
        Id = p.Id,
        Name = p.Name,
        Description = p.Description,
        Price = p.Price,
        StockQuantity = p.StockQuantity,
        Category = p.Category,
        ImageUrl = p.ImageUrl,
        CreatedAt = p.CreatedAt
    };
}
