namespace Api.Contracts;

public record CategoryRollupDto(
    string CategoryCode,
    string CategoryName,
    int MaxInherentScore,
    int MaxResidualScore
);

public record SummaryDto(
    IReadOnlyList<CategoryRollupDto> Categories,
    IReadOnlyList<RiskRowDto> TopResidualRisks
);
