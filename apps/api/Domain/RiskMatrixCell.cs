namespace Api.Domain;

public class RiskMatrixCell
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public int Impact { get; set; }          // 1-4
    public int Probability { get; set; }     // 1-4
    public int Score { get; set; }           // 1-16
}
