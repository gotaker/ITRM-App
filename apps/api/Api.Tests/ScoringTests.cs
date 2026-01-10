using Microsoft.EntityFrameworkCore;
using Api.Application;
using Api.Infrastructure;
using Xunit;

public class ScoringTests
{
    [Fact]
    public async Task Score_ReturnsExpected_For_Impact4_Prob4()
    {
        var opts = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase("testdb")
            .Options;

        var db = new AppDbContext(opts);
        await SeedData.EnsureSeededAsync(db);

        var svc = new RiskScoringService(db);
        var score = await svc.ScoreAsync(4, 4);
        Assert.Equal(16, score);
    }
}
