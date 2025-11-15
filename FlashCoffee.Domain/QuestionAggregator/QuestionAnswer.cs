using FlashCoffee.Domain.SeedWork;

namespace FlashCoffee.Domain.QuestionAggregator;

public class QuestionAnswer : IEntity<Guid>
{
    public Guid Id { get; set; }
    public Guid QuestionId { get; set; }
    public Guid QuestionOptionId { get; set; }
    public string Explaination { get; set; } = string.Empty;
}
