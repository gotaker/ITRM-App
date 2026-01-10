namespace Api.Domain;

public class Assessment
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public AssessmentType Type { get; set; }
    public string Name { get; set; } = string.Empty;
    public AssessmentStatus Status { get; set; } = AssessmentStatus.Draft;

    public Guid CurrentRevisionId { get; set; }
    public AssessmentRevision? CurrentRevision { get; set; }

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public string CreatedBy { get; set; } = "system";

    public List<AssessmentRevision> Revisions { get; set; } = new();
}
