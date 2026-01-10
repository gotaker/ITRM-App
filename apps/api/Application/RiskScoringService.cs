using Api.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Api.Application;

public class RiskScoringService
{
    private readonly AppDbContext _db;
    public RiskScoringService(AppDbContext db) => _db = db;

    public async Task<int> ScoreAsync(int impact, int probability, CancellationToken ct = default)
    {
        impact = Math.Clamp(impact, 1, 4);
        probability = Math.Clamp(probability, 1, 4);

        var cell = await _db.RiskMatrix
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Impact == impact && x.Probability == probability, ct);

        return cell?.Score ?? 1;
    }
}
