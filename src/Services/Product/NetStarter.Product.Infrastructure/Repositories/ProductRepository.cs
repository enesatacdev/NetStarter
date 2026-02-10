using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using NetStarter.Product.Domain.Entities;
using NetStarter.Product.Infrastructure.Data;
using NetStarter.Shared.Entities;
using NetStarter.Shared.Interfaces;

namespace NetStarter.Product.Infrastructure.Repositories;

public class ProductRepository : IRepository<ProductEntity>
{
    private readonly ProductDbContext _context;

    public ProductRepository(ProductDbContext context)
    {
        _context = context;
    }

    public async Task<ProductEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => await _context.Products.FindAsync([id], cancellationToken);

    public async Task<IEnumerable<ProductEntity>> GetAllAsync(CancellationToken cancellationToken = default)
        => await _context.Products.ToListAsync(cancellationToken);

    public async Task<IEnumerable<ProductEntity>> FindAsync(Expression<Func<ProductEntity, bool>> predicate, CancellationToken cancellationToken = default)
        => await _context.Products.Where(predicate).ToListAsync(cancellationToken);

    public async Task<ProductEntity> AddAsync(ProductEntity entity, CancellationToken cancellationToken = default)
    {
        await _context.Products.AddAsync(entity, cancellationToken);
        return entity;
    }

    public void Update(ProductEntity entity) => _context.Products.Update(entity);

    public void Delete(ProductEntity entity) => _context.Products.Remove(entity);

    public void SoftDelete(ProductEntity entity)
    {
        entity.IsDeleted = true;
        entity.UpdatedAt = DateTime.UtcNow;
        _context.Products.Update(entity);
    }

    public async Task<int> CountAsync(Expression<Func<ProductEntity, bool>>? predicate = null, CancellationToken cancellationToken = default)
        => predicate != null
            ? await _context.Products.CountAsync(predicate, cancellationToken)
            : await _context.Products.CountAsync(cancellationToken);

    public async Task<bool> AnyAsync(Expression<Func<ProductEntity, bool>> predicate, CancellationToken cancellationToken = default)
        => await _context.Products.AnyAsync(predicate, cancellationToken);

    public IQueryable<ProductEntity> Query() => _context.Products.AsQueryable();
}
