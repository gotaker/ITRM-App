using Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace Api.Infrastructure;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Assessment> Assessments => Set<Assessment>();
    public DbSet<AssessmentRevision> Revisions => Set<AssessmentRevision>();
    public DbSet<RiskCategory> RiskCategories => Set<RiskCategory>();
    public DbSet<RiskDefinition> RiskDefinitions => Set<RiskDefinition>();
    public DbSet<RiskInstance> RiskInstances => Set<RiskInstance>();
    public DbSet<RiskMatrixCell> RiskMatrix => Set<RiskMatrixCell>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Assessment>()
            .HasOne(a => a.CurrentRevision)
            .WithMany()
            .HasForeignKey(a => a.CurrentRevisionId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Assessment>()
            .HasMany(a => a.Revisions)
            .WithOne(r => r.Assessment)
            .HasForeignKey(r => r.AssessmentId);

        modelBuilder.Entity<RiskCategory>()
            .HasMany(c => c.Definitions)
            .WithOne(d => d.Category)
            .HasForeignKey(d => d.CategoryId);

        modelBuilder.Entity<RiskDefinition>()
            .HasMany(d => d.Instances)
            .WithOne(i => i.RiskDefinition)
            .HasForeignKey(i => i.RiskDefinitionId);

        modelBuilder.Entity<AssessmentRevision>()
            .HasMany(r => r.Risks)
            .WithOne(i => i.Revision)
            .HasForeignKey(i => i.RevisionId);

        // Seed via code on startup (to keep migrations smaller).
    }
}
