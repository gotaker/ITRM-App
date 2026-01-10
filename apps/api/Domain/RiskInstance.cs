namespace Api.Domain;

public class RiskInstance
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid RevisionId { get; set; }
    public AssessmentRevision? Revision { get; set; }

    public Guid RiskDefinitionId { get; set; }
    public RiskDefinition? RiskDefinition { get; set; }

    public string Comments { get; set; } = string.Empty;

    public int InherentImpact { get; set; } = 1;       // 1-4
    public int InherentProbability { get; set; } = 1;  // 1-4
    public int InherentScore { get; set; } = 1;

    public string MitigationActions { get; set; } = string.Empty;
    public decimal? MitigationCost { get; set; }

    public int ResidualImpact { get; set; } = 1;
    public int ResidualProbability { get; set; } = 1;
    public int ResidualScore { get; set; } = 1;

    public string Responsible { get; set; } = string.Empty;
    public string RevisionInfo { get; set; } = string.Empty;
}
