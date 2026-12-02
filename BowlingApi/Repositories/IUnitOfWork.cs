namespace BowlingApi.Data;

public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken ct);

    Task ExecuteInTransactionAsync(Func<Task> work, CancellationToken ct);
}