using Microsoft.EntityFrameworkCore;

namespace BowlingApi.Data;

public class UnitOfWork : IUnitOfWork
{
    private readonly BowlingDbContext _db;

    public UnitOfWork(BowlingDbContext db)
    {
        _db = db;
    }

    public Task<int> SaveChangesAsync(CancellationToken ct)
    {
        return _db.SaveChangesAsync(ct);
    }

    // If work() throws, the transaction is disposed without committing, which rolls it back.
    public async Task ExecuteInTransactionAsync(Func<Task> work, CancellationToken ct)
    {
        await using var tx = await _db.Database.BeginTransactionAsync(ct);
        await work();
        await _db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
    }
}