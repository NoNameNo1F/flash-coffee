using FlashCoffee.Domain.SeedWork;

namespace FlashCoffee.Domain.QuestionAggregator;

public class QuestionCategory : IAggregateRoot, IEntity<int>
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int ParentId { get; set; }
}
