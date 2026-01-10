using System;
using Api.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

#nullable disable

namespace Api.Migrations
{
    [DbContext(typeof(AppDbContext))]
    partial class AppDbContextModelSnapshot : ModelSnapshot
    {
        protected override void BuildModel(ModelBuilder modelBuilder)
        {
            modelBuilder
                .HasAnnotation("ProductVersion", "8.0.6")
                .HasAnnotation("Relational:MaxIdentifierLength", 63);

            Npgsql.EntityFrameworkCore.PostgreSQL.Metadata.NpgsqlModelBuilderExtensions.UseIdentityByDefaultColumns(modelBuilder);

            modelBuilder.Entity("Api.Domain.Assessment", b =>
            {
                b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uuid");
                b.Property<DateTimeOffset>("CreatedAt").HasColumnType("timestamp with time zone");
                b.Property<string>("CreatedBy").IsRequired().HasColumnType("text");
                b.Property<Guid>("CurrentRevisionId").HasColumnType("uuid");
                b.Property<string>("Name").IsRequired().HasColumnType("text");
                b.Property<int>("Status").HasColumnType("integer");
                b.Property<int>("Type").HasColumnType("integer");
                b.HasKey("Id");
                b.ToTable("Assessments");
            });

            modelBuilder.Entity("Api.Domain.AssessmentRevision", b =>
            {
                b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uuid");
                b.Property<Guid>("AssessmentId").HasColumnType("uuid");
                b.Property<DateTimeOffset>("CreatedAt").HasColumnType("timestamp with time zone");
                b.Property<string>("CreatedBy").IsRequired().HasColumnType("text");
                b.Property<string>("Notes").IsRequired().HasColumnType("text");
                b.Property<int>("RevisionNumber").HasColumnType("integer");
                b.HasKey("Id");
                b.HasIndex("AssessmentId");
                b.ToTable("Revisions");
            });

            modelBuilder.Entity("Api.Domain.RiskCategory", b =>
            {
                b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uuid");
                b.Property<int>("AssessmentType").HasColumnType("integer");
                b.Property<string>("Code").IsRequired().HasColumnType("text");
                b.Property<string>("Name").IsRequired().HasColumnType("text");
                b.HasKey("Id");
                b.ToTable("RiskCategories");
            });

            modelBuilder.Entity("Api.Domain.RiskDefinition", b =>
            {
                b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uuid");
                b.Property<int>("AssessmentType").HasColumnType("integer");
                b.Property<Guid>("CategoryId").HasColumnType("uuid");
                b.Property<string>("Code").IsRequired().HasColumnType("text");
                b.Property<string>("Description").IsRequired().HasColumnType("text");
                b.Property<string>("HelpLink").IsRequired().HasColumnType("text");
                b.Property<string>("QuestionText").IsRequired().HasColumnType("text");
                b.Property<string>("Title").IsRequired().HasColumnType("text");
                b.HasKey("Id");
                b.HasIndex("CategoryId");
                b.ToTable("RiskDefinitions");
            });

            modelBuilder.Entity("Api.Domain.RiskInstance", b =>
            {
                b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uuid");
                b.Property<string>("Comments").IsRequired().HasColumnType("text");
                b.Property<int>("InherentImpact").HasColumnType("integer");
                b.Property<int>("InherentProbability").HasColumnType("integer");
                b.Property<int>("InherentScore").HasColumnType("integer");
                b.Property<string>("MitigationActions").IsRequired().HasColumnType("text");
                b.Property<decimal?>("MitigationCost").HasColumnType("numeric");
                b.Property<int>("ResidualImpact").HasColumnType("integer");
                b.Property<int>("ResidualProbability").HasColumnType("integer");
                b.Property<int>("ResidualScore").HasColumnType("integer");
                b.Property<Guid>("RevisionId").HasColumnType("uuid");
                b.Property<string>("Responsible").IsRequired().HasColumnType("text");
                b.Property<Guid>("RiskDefinitionId").HasColumnType("uuid");
                b.Property<string>("RevisionInfo").IsRequired().HasColumnType("text");
                b.HasKey("Id");
                b.HasIndex("RevisionId");
                b.HasIndex("RiskDefinitionId");
                b.ToTable("RiskInstances");
            });

            modelBuilder.Entity("Api.Domain.RiskMatrixCell", b =>
            {
                b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uuid");
                b.Property<int>("Impact").HasColumnType("integer");
                b.Property<int>("Probability").HasColumnType("integer");
                b.Property<int>("Score").HasColumnType("integer");
                b.HasKey("Id");
                b.ToTable("RiskMatrix");
            });

            modelBuilder.Entity("Api.Domain.AssessmentRevision", b =>
            {
                b.HasOne("Api.Domain.Assessment", "Assessment")
                    .WithMany("Revisions")
                    .HasForeignKey("AssessmentId")
                    .OnDelete(DeleteBehavior.Cascade)
                    .IsRequired();
            });

            modelBuilder.Entity("Api.Domain.RiskDefinition", b =>
            {
                b.HasOne("Api.Domain.RiskCategory", "Category")
                    .WithMany("Definitions")
                    .HasForeignKey("CategoryId")
                    .OnDelete(DeleteBehavior.Cascade)
                    .IsRequired();
            });

            modelBuilder.Entity("Api.Domain.RiskInstance", b =>
            {
                b.HasOne("Api.Domain.AssessmentRevision", "Revision")
                    .WithMany("Risks")
                    .HasForeignKey("RevisionId")
                    .OnDelete(DeleteBehavior.Cascade)
                    .IsRequired();

                b.HasOne("Api.Domain.RiskDefinition", "RiskDefinition")
                    .WithMany("Instances")
                    .HasForeignKey("RiskDefinitionId")
                    .OnDelete(DeleteBehavior.Cascade)
                    .IsRequired();
            });
        }
    }
}
