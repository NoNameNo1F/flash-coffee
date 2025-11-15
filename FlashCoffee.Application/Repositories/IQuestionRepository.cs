using FlashCoffee.Domain.QuestionAggregator;

namespace FlashCoffee.Application.Repositories;

public interface IQuestionRepository //: IRepository
{
    Task<(List<Question>, int)> GetQuestionsAsync(int pageNumber, int pageSize, CancellationToken cancellationToken);
    public Task<Question?> GetQuestionByIdAsync(Guid questionSid, CancellationToken cancellationToken);
    public Task<Guid> CreateQuestionAsync(Question question, CancellationToken cancellationToken);
    public Task<bool> DeleteQuestionAsync(Question question, CancellationToken cancellationToken);
}
