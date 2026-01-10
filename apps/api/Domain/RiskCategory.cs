namespace Api.Domain;

public class RiskCategory
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public AssessmentType AssessmentType { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;

    public List<RiskDefinition> Definitions { get; set; } = new();
}
