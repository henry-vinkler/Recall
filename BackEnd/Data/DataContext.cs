using Microsoft.EntityFrameworkCore;
using RecallApi.Models;
using RecallApi.Utils;

namespace RecallApi.Data;

public class DataContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<QuizSourceDocument> QuizSource { get; set; }
    public DbSet<Questionnaire> Questionnaires { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<QuizSourceDocument>()
            .Property(x => x.Id)
            .ValueGeneratedOnAdd();

        modelBuilder.Entity<QuizSourceDocument>()
            .HasIndex(x => x.Slug)
            .IsUnique();

        modelBuilder.Entity<QuizSourceDocument>().HasData(
            new QuizSourceDocument
            {
                Id = Guid.NewGuid(),
                Title = "Sample Quiz Source 1",
                Slug = SlugHelper.GenerateSlug("Sample Quiz Source 1"),
                Content = "This is the content of sample quiz source 1.",
                Description = "Description for sample quiz source 1",
                Category = "General Knowledge",
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            },
            new QuizSourceDocument
            {
                Id = Guid.NewGuid(),
                Title = "Sample Quiz Source 2",
                Slug = SlugHelper.GenerateSlug("Sample Quiz Source 2"),
                Content = "This is the content of sample quiz source 2.",
                Description = "Description for sample quiz source 2",
                Category = "Science",
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            }
        );
        
    // //    modelBuilder.Entity<Questionnaire>().HasData(
    //         new Questionnaire
    //         {
    //             Id = 1,
    //             Title = "Küsimustik 1",
    //             Description = "Kirjeldus 1"
    //         },
    //         new Questionnaire
    //         {
    //             Id = 2,
    //             Title = "Küsimustik 2",
    //             Description = "Kirjeldus 2"
    //         }
    //     );
    }
}