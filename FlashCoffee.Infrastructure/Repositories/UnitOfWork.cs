using FlashCoffee.Domain.SeedWork;

namespace FlashCoffee.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly FlashCoffeeDbContext _dbContext;

    public UnitOfWork(FlashCoffeeDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<int> CommitAsync(CancellationToken cancellationToken)
    {
        return await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
