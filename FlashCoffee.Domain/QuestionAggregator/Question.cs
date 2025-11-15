using FlashCoffee.Domain.SeedWork;

namespace FlashCoffee.Domain.QuestionAggregator;

public class Question : IAggregateRoot, IEntity<Guid>, IAuditable
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;

    private readonly List<QuestionOption> _options = new();
    public IReadOnlyList<QuestionOption> Options => _options.AsReadOnly();

    private readonly List<QuestionAnswer> _answers = new();
    public IReadOnlyList<QuestionAnswer> Answers => _answers.AsReadOnly();

    private readonly List<QuestionTag> _tags = new();
    public IReadOnlyList<QuestionTag> Tags => _tags.AsReadOnly();

    public float[] EmbbededVector { get; set; } = Array.Empty<float>();
    public QuestionLevel Severity { get; set; }
    public QuestionType Type { get; set; }
    public int CategoryId { get; set; }
    public DateTime CreatedAt { get; set; }
    public Guid CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public Guid? UpdatedBy { get; set; }
}
