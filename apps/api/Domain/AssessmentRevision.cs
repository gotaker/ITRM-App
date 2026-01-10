namespace Api.Domain;

public class AssessmentRevision
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid AssessmentId { get; set; }
    public Assessment? Assessment { get; set; }

    public int RevisionNumber { get; set; } = 1;
    public string Notes { get; set; } = string.Empty;

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public string CreatedBy { get; set; } = "system";

    public List<RiskInstance> Risks { get; set; } = new();
}
