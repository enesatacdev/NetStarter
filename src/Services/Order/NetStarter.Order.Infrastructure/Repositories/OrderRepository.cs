using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using NetStarter.Order.Domain.Entities;
using NetStarter.Order.Infrastructure.Data;
using NetStarter.Shared.Interfaces;

namespace NetStarter.Order.Infrastructure.Repositories;

public class OrderRepository : IRepository<OrderEntity>
{
    private readonly OrderDbContext _context;

    public OrderRepository(OrderDbContext context) => _context = context;

    public async Task<OrderEntity?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await _context.Orders.Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == id, ct);

    public async Task<IEnumerable<OrderEntity>> GetAllAsync(CancellationToken ct = default)
        => await _context.Orders.Include(o => o.Items).ToListAsync(ct);

    public async Task<IEnumerable<OrderEntity>> FindAsync(Expression<Func<OrderEntity, bool>> predicate, CancellationToken ct = default)
        => await _context.Orders.Include(o => o.Items).Where(predicate).ToListAsync(ct);

    public async Task<OrderEntity> AddAsync(OrderEntity entity, CancellationToken ct = default)
    {
        await _context.Orders.AddAsync(entity, ct);
        return entity;
    }

    public void Update(OrderEntity entity) => _context.Orders.Update(entity);
    public void Delete(OrderEntity entity) => _context.Orders.Remove(entity);
    public void SoftDelete(OrderEntity entity) { entity.IsDeleted = true; _context.Orders.Update(entity); }

    public async Task<int> CountAsync(Expression<Func<OrderEntity, bool>>? predicate = null, CancellationToken ct = default)
        => predicate != null ? await _context.Orders.CountAsync(predicate, ct) : await _context.Orders.CountAsync(ct);

    public async Task<bool> AnyAsync(Expression<Func<OrderEntity, bool>> predicate, CancellationToken ct = default)
        => await _context.Orders.AnyAsync(predicate, ct);

    public IQueryable<OrderEntity> Query() => _context.Orders.Include(o => o.Items).AsQueryable();
}


