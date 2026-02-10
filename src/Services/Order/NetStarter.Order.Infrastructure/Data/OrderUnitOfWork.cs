using NetStarter.Order.Infrastructure.Data;
using NetStarter.Shared.Interfaces;

namespace NetStarter.Order.Infrastructure.Data;

public class OrderUnitOfWork : IUnitOfWork
{
    private readonly OrderDbContext _context;
    private Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction? _transaction;

    public OrderUnitOfWork(OrderDbContext context) => _context = context;

    public async Task<int> SaveChangesAsync(CancellationToken ct = default) => await _context.SaveChangesAsync(ct);

    public async Task BeginTransactionAsync(CancellationToken ct = default)
        => _transaction = await _context.Database.BeginTransactionAsync(ct);

    public async Task CommitTransactionAsync(CancellationToken ct = default)
    {
        if (_transaction != null) { await _transaction.CommitAsync(ct); await _transaction.DisposeAsync(); _transaction = null; }
    }

    public async Task RollbackTransactionAsync(CancellationToken ct = default)
    {
        if (_transaction != null) { await _transaction.RollbackAsync(ct); await _transaction.DisposeAsync(); _transaction = null; }
    }

    public void Dispose() { _transaction?.Dispose(); _context.Dispose(); }
}
