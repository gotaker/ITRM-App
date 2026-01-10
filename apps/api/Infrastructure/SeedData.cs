using Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace Api.Infrastructure;

public static class SeedData
{
    public static async Task EnsureSeededAsync(AppDbContext db)
    {
        // Risk matrix (Excel mapping)
        if (!await db.RiskMatrix.AnyAsync())
        {
            var cells = new List<RiskMatrixCell>
            {
                // Impact 1
                new() { Impact = 1, Probability = 1, Score = 1 },
                new() { Impact = 1, Probability = 2, Score = 2 },
                new() { Impact = 1, Probability = 3, Score = 5 },
                new() { Impact = 1, Probability = 4, Score = 7 },
                // Impact 2
                new() { Impact = 2, Probability = 1, Score = 3 },
                new() { Impact = 2, Probability = 2, Score = 4 },
                new() { Impact = 2, Probability = 3, Score = 8 },
                new() { Impact = 2, Probability = 4, Score = 11 },
                // Impact 3
                new() { Impact = 3, Probability = 1, Score = 6 },
                new() { Impact = 3, Probability = 2, Score = 9 },
                new() { Impact = 3, Probability = 3, Score = 13 },
                new() { Impact = 3, Probability = 4, Score = 14 },
                // Impact 4
                new() { Impact = 4, Probability = 1, Score = 10 },
                new() { Impact = 4, Probability = 2, Score = 12 },
                new() { Impact = 4, Probability = 3, Score = 15 },
                new() { Impact = 4, Probability = 4, Score = 16 },
            };
            db.RiskMatrix.AddRange(cells);
            await db.SaveChangesAsync();
        }

        // Minimal risk library (extend later with full Excel-derived library)
        if (!await db.RiskCategories.AnyAsync())
        {
            var q = new RiskCategory { AssessmentType = AssessmentType.Project, Code = "Q", Name = "Quality" };
            var t = new RiskCategory { AssessmentType = AssessmentType.Project, Code = "T", Name = "Time" };
            var e = new RiskCategory { AssessmentType = AssessmentType.Enterprise, Code = "IS", Name = "Information Security" };

            db.RiskCategories.AddRange(q, t, e);
            await db.SaveChangesAsync();

            db.RiskDefinitions.AddRange(
                new RiskDefinition { AssessmentType = AssessmentType.Project, CategoryId = q.Id, Code = "Q1", Title = "Processes and tools", QuestionText = "Are processes and tools inadequate or unproven?" },
                new RiskDefinition { AssessmentType = AssessmentType.Project, CategoryId = t.Id, Code = "T1", Title = "Schedule realism", QuestionText = "Is the schedule overly aggressive or unrealistic?" },
                new RiskDefinition { AssessmentType = AssessmentType.Enterprise, CategoryId = e.Id, Code = "IS17", Title = "Security controls", Description = "Are security controls insufficient for the change?" }
            );
            await db.SaveChangesAsync();
        }
    }
}
