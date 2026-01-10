using Api.Application;
using Api.Contracts;
using Api.Domain;
using Api.Infrastructure;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddScoped<RiskScoringService>();

// Auth (Keycloak). MVP: validate issuer + signature; do not require audience to avoid extra KC config.
var authority = builder.Configuration["Auth:Authority"] ?? "http://localhost:8090/realms/itrm";
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        o.Authority = authority;
        o.RequireHttpsMetadata = false;
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateAudience = false
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

// EnsureCreated + seed (MVP mode: no migrations)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.EnsureCreatedAsync();
    await SeedData.EnsureSeededAsync(db);
}

app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/health", () => Results.Ok("OK"));

// --- Assessments ---
app.MapGet("/api/assessments", async (AppDbContext db) =>
{
    var items = await db.Assessments
        .AsNoTracking()
        .OrderByDescending(a => a.CreatedAt)
        .Select(a => new AssessmentListItem(a.Id, a.Type, a.Name, a.Status, a.CurrentRevisionId, a.CreatedAt, a.CreatedBy))
        .ToListAsync();

    return Results.Ok(items);
}).RequireAuthorization();

app.MapPost("/api/assessments", async (CreateAssessmentRequest req, AppDbContext db, HttpContext http) =>
{
    var user = http.User?.Identity?.Name ?? "user";

    var assessment = new Assessment
    {
        Type = req.Type,
        Name = req.Name.Trim(),
        CreatedBy = user
    };

    var revision = new AssessmentRevision
    {
        AssessmentId = assessment.Id,
        RevisionNumber = 1,
        CreatedBy = user,
        Notes = "Initial revision"
    };

    assessment.Revisions.Add(revision);
    assessment.CurrentRevisionId = revision.Id;

    db.Assessments.Add(assessment);
    await db.SaveChangesAsync();

    // Create RiskInstances for all definitions of that assessment type
    var defs = await db.RiskDefinitions
        .Where(d => d.AssessmentType == req.Type)
        .ToListAsync();

    var scorer = new RiskScoringService(db);
    foreach (var def in defs)
    {
        var inherentScore = await scorer.ScoreAsync(1, 1);
        var residualScore = inherentScore;
        db.RiskInstances.Add(new RiskInstance
        {
            RevisionId = revision.Id,
            RiskDefinitionId = def.Id,
            InherentImpact = 1,
            InherentProbability = 1,
            InherentScore = inherentScore,
            ResidualImpact = 1,
            ResidualProbability = 1,
            ResidualScore = residualScore
        });
    }

    await db.SaveChangesAsync();

    return Results.Created($"/api/assessments/{assessment.Id}",
        new AssessmentDetail(assessment.Id, assessment.Type, assessment.Name, assessment.Status, assessment.CurrentRevisionId));
}).RequireAuthorization();

app.MapGet("/api/assessments/{id:guid}", async (Guid id, AppDbContext db) =>
{
    var a = await db.Assessments.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    return a is null
        ? Results.NotFound()
        : Results.Ok(new AssessmentDetail(a.Id, a.Type, a.Name, a.Status, a.CurrentRevisionId));
}).RequireAuthorization();

// --- Risks ---
app.MapGet("/api/revisions/{revisionId:guid}/risks", async (Guid revisionId, AppDbContext db) =>
{
    var rows = await db.RiskInstances
        .AsNoTracking()
        .Where(r => r.RevisionId == revisionId)
        .Include(r => r.RiskDefinition)!.ThenInclude(d => d.Category)
        .OrderBy(r => r.RiskDefinition!.Category!.Code)
        .ThenBy(r => r.RiskDefinition!.Code)
        .Select(r => new RiskRowDto(
            r.Id,
            r.RiskDefinition!.Code,
            r.RiskDefinition!.Title,
            r.RiskDefinition!.Category!.Code,
            r.RiskDefinition!.Category!.Name,
            r.Comments,
            r.InherentImpact,
            r.InherentProbability,
            r.InherentScore,
            r.MitigationActions,
            r.MitigationCost,
            r.ResidualImpact,
            r.ResidualProbability,
            r.ResidualScore,
            r.Responsible,
            r.RevisionInfo
        ))
        .ToListAsync();

    return Results.Ok(rows);
}).RequireAuthorization();

app.MapPatch("/api/risks/{riskId:guid}", async (Guid riskId, PatchRiskRequest patch, AppDbContext db, RiskScoringService scoring) =>
{
    var risk = await db.RiskInstances.Include(r => r.RiskDefinition).FirstOrDefaultAsync(r => r.Id == riskId);
    if (risk is null) return Results.NotFound();

    if (patch.Comments is not null) risk.Comments = patch.Comments;
    if (patch.MitigationActions is not null) risk.MitigationActions = patch.MitigationActions;
    if (patch.MitigationCost.HasValue) risk.MitigationCost = patch.MitigationCost;
    if (patch.Responsible is not null) risk.Responsible = patch.Responsible;
    if (patch.RevisionInfo is not null) risk.RevisionInfo = patch.RevisionInfo;

    if (patch.InherentImpact.HasValue) risk.InherentImpact = Math.Clamp(patch.InherentImpact.Value, 1, 4);
    if (patch.InherentProbability.HasValue) risk.InherentProbability = Math.Clamp(patch.InherentProbability.Value, 1, 4);
    if (patch.ResidualImpact.HasValue) risk.ResidualImpact = Math.Clamp(patch.ResidualImpact.Value, 1, 4);
    if (patch.ResidualProbability.HasValue) risk.ResidualProbability = Math.Clamp(patch.ResidualProbability.Value, 1, 4);

    risk.InherentScore = await scoring.ScoreAsync(risk.InherentImpact, risk.InherentProbability);
    risk.ResidualScore = await scoring.ScoreAsync(risk.ResidualImpact, risk.ResidualProbability);

    await db.SaveChangesAsync();
    return Results.NoContent();
}).RequireAuthorization();

// --- Summary ---
app.MapGet("/api/revisions/{revisionId:guid}/summary", async (Guid revisionId, AppDbContext db) =>
{
    var rows = await db.RiskInstances
        .AsNoTracking()
        .Where(r => r.RevisionId == revisionId)
        .Include(r => r.RiskDefinition)!.ThenInclude(d => d.Category)
        .ToListAsync();

    var categoryRollups = rows
        .GroupBy(r => new { r.RiskDefinition!.Category!.Code, r.RiskDefinition!.Category!.Name })
        .Select(g => new CategoryRollupDto(
            g.Key.Code,
            g.Key.Name,
            g.Max(x => x.InherentScore),
            g.Max(x => x.ResidualScore)
        ))
        .OrderBy(x => x.CategoryCode)
        .ToList();

    var top = rows
        .OrderByDescending(r => r.ResidualScore)
        .ThenByDescending(r => r.InherentScore)
        .Take(5)
        .Select(r => new RiskRowDto(
            r.Id,
            r.RiskDefinition!.Code,
            r.RiskDefinition!.Title,
            r.RiskDefinition!.Category!.Code,
            r.RiskDefinition!.Category!.Name,
            r.Comments,
            r.InherentImpact,
            r.InherentProbability,
            r.InherentScore,
            r.MitigationActions,
            r.MitigationCost,
            r.ResidualImpact,
            r.ResidualProbability,
            r.ResidualScore,
            r.Responsible,
            r.RevisionInfo
        ))
        .ToList();

    return Results.Ok(new SummaryDto(categoryRollups, top));
}).RequireAuthorization();

app.Run();
