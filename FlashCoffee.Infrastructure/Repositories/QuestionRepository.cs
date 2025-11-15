using FlashCoffee.Application.Repositories;
using FlashCoffee.Domain.QuestionAggregator;
using Microsoft.EntityFrameworkCore;

namespace FlashCoffee.Infrastructure.Repositories;

public class QuestionRepository : IQuestionRepository
{
    private readonly FlashCoffeeDbContext _dbContext;

    public QuestionRepository(FlashCoffeeDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    //public async Task<DataTable> ExecuteStoreProcedure(string procedureName, params KeyValuePair<string, object?>[] parameters, CancellationToken ct)
    //{
    //    //await _dbContext.Questions.FromSqlRaw("EXEC " + procedureName).ToListAsync();
    //    throw new NotImplementedException();
    //}

    public async Task<(List<Question>, int)> GetQuestionsAsync(int pageNumber, int pageSize, CancellationToken cancellationToken)
    {
        var query = _dbContext.Questions.AsNoTracking();
        var questions = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var totalRecords = await query.CountAsync(cancellationToken);

        return (questions, totalRecords);
    }

    public async Task<Question?> GetQuestionByIdAsync(Guid questionSid, CancellationToken cancellationToken)
    {
        return await _dbContext.Questions
            .FirstOrDefaultAsync(q => q.Id == questionSid, cancellationToken);
    }

    public async Task<Guid> CreateQuestionAsync(Question question, CancellationToken cancellationToken)
    {
        var entity = await _dbContext.Questions.AddAsync(question, cancellationToken);
        return entity.Entity.Id;
    }

    public async Task<bool> DeleteQuestionAsync(Question question, CancellationToken cancellationToken)
    {
        var entity = _dbContext.Questions.Remove(question);
        return entity != null;
    }
}
