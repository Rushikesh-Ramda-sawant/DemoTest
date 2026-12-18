using System.Data;
using EFCoreDemo.Persistence;
using EFCoreDemo.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EFCoreDemo.Services.Services;

public sealed class UnitOfWork(AppDbContext dbContext) : IUnitOfWork
{
    public async Task<TResult> ExecuteInTransactionAsync<TResult>(
        Func<CancellationToken, Task<TResult>> operation,
        IsolationLevel isolationLevel,
        CancellationToken cancellationToken)
    {
        await using var transaction = await dbContext.Database
            .BeginTransactionAsync(isolationLevel, cancellationToken);
        var result = await operation(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return result;
    }
}
