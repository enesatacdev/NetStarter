using NetStarter.Product.Application.DTOs;
using NetStarter.Product.Application.Services;
using NetStarter.Shared.Models;

namespace NetStarter.Product.Application.Interfaces;

public interface IProductService
{
    Task<Result<PaginatedResult<ProductDto>>> GetAllAsync(PaginationQuery query);
    Task<Result<ProductDto>> GetByIdAsync(Guid id);
    Task<Result<ProductDto>> CreateAsync(CreateProductRequest request);
    Task<Result<ProductDto>> UpdateAsync(Guid id, UpdateProductRequest request);
    Task<Result> DeleteAsync(Guid id);
    Task<Result<IEnumerable<ProductDto>>> SearchAsync(string query, int page, int pageSize);
}
