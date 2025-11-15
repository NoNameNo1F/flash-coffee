using FlashCoffee.Domain.SeedWork;

namespace FlashCoffee.Domain.QuestionAggregator;

public class QuestionOption : IEntity<Guid>
{
    public Guid Id { get; set; }
    public Guid QuestionId { get; set; }
    public string Text { get; set; } = string.Empty;
}
