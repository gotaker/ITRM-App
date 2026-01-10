using Api.Domain;

namespace Api.Contracts;

public record CreateAssessmentRequest(AssessmentType Type, string Name);

public record AssessmentListItem(
    Guid Id,
    AssessmentType Type,
    string Name,
    AssessmentStatus Status,
    Guid CurrentRevisionId,
    DateTimeOffset CreatedAt,
    string CreatedBy
);

public record AssessmentDetail(
    Guid Id,
    AssessmentType Type,
    string Name,
    AssessmentStatus Status,
    Guid CurrentRevisionId
);
