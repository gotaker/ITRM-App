namespace Api.Domain;

public class RiskDefinition
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public AssessmentType AssessmentType { get; set; }

    public Guid CategoryId { get; set; }
    public RiskCategory? Category { get; set; }

    public string Code { get; set; } = string.Empty;     // e.g., Q1, T2, St1
    public string Title { get; set; } = string.Empty;    // driver/topic
    public string QuestionText { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string HelpLink { get; set; } = string.Empty;

    public List<RiskInstance> Instances { get; set; } = new();
}
