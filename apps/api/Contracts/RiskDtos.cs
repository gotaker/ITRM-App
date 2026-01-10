namespace Api.Contracts;

public record RiskRowDto(
    Guid Id,
    string Code,
    string Title,
    string CategoryCode,
    string CategoryName,
    string Comments,
    int InherentImpact,
    int InherentProbability,
    int InherentScore,
    string MitigationActions,
    decimal? MitigationCost,
    int ResidualImpact,
    int ResidualProbability,
    int ResidualScore,
    string Responsible,
    string RevisionInfo
);

public record PatchRiskRequest(
    string? Comments,
    int? InherentImpact,
    int? InherentProbability,
    string? MitigationActions,
    decimal? MitigationCost,
    int? ResidualImpact,
    int? ResidualProbability,
    string? Responsible,
    string? RevisionInfo
);
