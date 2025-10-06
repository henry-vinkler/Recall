using Microsoft.EntityFrameworkCore;
using RecallApi.Models;

namespace RecallApi.Data;

public class DataContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<QuizSourceDocument> QuizSource { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<QuizSourceDocument>()
            .Property(x => x.Id)
            .ValueGeneratedOnAdd();

        modelBuilder.Entity<QuizSourceDocument>().HasData(
            new QuizSourceDocument
            {
                Id = 1,
                Title = "Sample Quiz Source 1",
                Content = "This is the content of sample quiz source 1.",
                Description = "Description for sample quiz source 1",
                Category = "General Knowledge",
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            },
            new QuizSourceDocument
            {
                Id = 2,
                Title = "Sample Quiz Source 2",
                Content = "This is the content of sample quiz source 2.",
                Description = "Description for sample quiz source 2",
                Category = "Science",
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            }
        );
    }
}