using Microsoft.EntityFrameworkCore;
using RecallApi.Models.Classes;
using RecallApi.Models.Enums;
using RecallApi.Services;
using RecallApi.Utils;

namespace RecallApi.Data;

public class DataContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<User> Users { get; set; }
    public DbSet<Group> Groups { get; set; }
    public DbSet<QuizSource> QuizSource { get; set; }
    public DbSet<Quiz> Quizzes { get; set; }
    public DbSet<Question> Questions { get; set; }
    public DbSet<Answer> Answers { get; set; }
    public DbSet<QuizSession> QuizSessions { get; set; }
    public DbSet<AnswerAttempt> AnswerAttempts { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.HasIndex(e => e.Email).IsUnique();
            entity.HasIndex(e => e.Username).IsUnique();

            entity.HasMany(e => e.QuizSources)
                .WithOne(q => q.User)
                .HasForeignKey(q => q.UserId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasMany(e => e.Quizzes)
                .WithOne(q => q.User)
                .HasForeignKey(q => q.UserId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<QuizSource>()
            .Property(x => x.Id)
            .ValueGeneratedOnAdd();

        modelBuilder.Entity<QuizSource>()
            .HasIndex(x => x.Slug)
            .IsUnique();

        modelBuilder.Entity<Quiz>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.HasIndex(e => e.Slug).IsUnique();
            entity.HasIndex(e => e.QuizSourceId);

            entity.HasOne(d => d.QuizSource)
                  .WithMany()
                  .HasForeignKey(d => d.QuizSourceId);
        });

        modelBuilder.Entity<Question>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.HasIndex(e => e.QuizId);

            entity.HasOne(d => d.Quiz)
                  .WithMany(p => p.Questions)
                  .HasForeignKey(d => d.QuizId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Group>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.Name).IsRequired().HasMaxLength(255);
            entity.Property(e => e.Description).HasMaxLength(500);

            entity.HasOne(g => g.Owner)
                .WithMany(u => u.OwnedGroups)
                .HasForeignKey(g => g.OwnerId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasMany(g => g.Users)
                .WithMany(u => u.Groups)
                .UsingEntity<Dictionary<string, object>>(
                    "GroupUser",
                    j => j.HasOne<User>()
                          .WithMany()
                          .HasForeignKey("UserId")
                          .OnDelete(DeleteBehavior.Cascade),
                    j => j.HasOne<Group>()
                          .WithMany()
                          .HasForeignKey("GroupId")
                          .OnDelete(DeleteBehavior.Cascade));
        });

        modelBuilder.Entity<Answer>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.HasIndex(e => e.QuestionId);

            entity.HasOne(d => d.Question)
                  .WithMany(p => p.Answers)
                  .HasForeignKey(d => d.QuestionId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<QuizSession>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.HasIndex(e => e.QuizId);
            entity.HasIndex(e => e.UserId);

            entity.HasOne(s => s.Quiz)
                  .WithMany()
                  .HasForeignKey(s => s.QuizId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(s => s.User)
                  .WithMany(u => u.QuizSessions)
                  .HasForeignKey(s => s.UserId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasMany(s => s.AnswerAttempts)
                  .WithOne(a => a.QuizSession!)
                  .HasForeignKey(a => a.QuizSessionId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<AnswerAttempt>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.HasIndex(e => e.QuizSessionId);
            entity.HasIndex(e => e.QuestionId);
            entity.HasIndex(e => e.SelectedAnswerId);

            entity.HasOne(a => a.Question)
                  .WithMany(q => q.AnswerAttempts)
                  .HasForeignKey(a => a.QuestionId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(a => a.SelectedAnswer)
                  .WithMany(a => a.AnswerAttempts)
                  .HasForeignKey(a => a.SelectedAnswerId)
                  .OnDelete(DeleteBehavior.Restrict);
        });


        var basicUser = new User
        {
            Id = Guid.Parse("00000000-0000-0000-0000-000000000001"),
            FirstName = "Aadu",
            LastName = "Metsataga",
            Username = "basic",
            Email = "basic@example.com",
            PasswordHash = new PasswordHashingService().HashPassword("asdf1234!"),
            CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
        };

        modelBuilder.Entity<User>().HasData(basicUser);

        var quizSource1Id = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var quizSource2Id = Guid.Parse("22222222-2222-2222-2222-222222222222");
        var sampleQuizId = Guid.Parse("33333333-3333-3333-3333-333333333333");
        var question1Id = Guid.Parse("44444444-4444-4444-4444-444444444444");
        var question2Id = Guid.Parse("55555555-5555-5555-5555-555555555555");

        modelBuilder.Entity<QuizSource>().HasData(
                new QuizSource
                {
                    Id = quizSource1Id,
                    UserId = basicUser.Id,
                    Title = "Sample Quiz Source 1",
                    Slug = SlugHelper.GenerateSlug("Sample Quiz Source 1"),
                    Content = "General knowledge covers a wide range of topics. For instance, in history, the famous ship Titanic sank on its maiden voyage in the year 1912. In geography, a common point of confusion is the capital of Australia, which is actually Canberra, not the more populous city of Sydney. Science provides many facts, such as the chemical symbol for gold being Au, derived from its Latin name 'aurum'. Moving to the arts, the iconic Mona Lisa, known for its enigmatic smile, was painted by the Italian Renaissance artist Leonardo da Vinci. Finally, in the realm of pop culture, the dark and gritty fictional metropolis protected by the superhero Batman is known as Gotham City.",
                    Description = "General knowledge test material covering history, geography, science, arts, and pop culture",
                    Category = "General Knowledge",
                    CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    IsActive = true
                },
                new QuizSource
                {
                    Id = quizSource2Id,
                    UserId = basicUser.Id,
                    Title = "Sample Quiz Source 2",
                    Slug = SlugHelper.GenerateSlug("Sample Quiz Source 2"),
                    Content = "General knowledge covers a wide range of topics. For instance, in history, the famous ship Titanic sank on its maiden voyage in the year 1912. In geography, a common point of confusion is the capital of Australia, which is actually Canberra, not the more populous city of Sydney. Science provides many facts, such as the chemical symbol for gold being Au, derived from its Latin name 'aurum'. Moving to the arts, the iconic Mona Lisa, known for its enigmatic smile, was painted by the Italian Renaissance artist Leonardo da Vinci. Finally, in the realm of pop culture, the dark and gritty fictional metropolis protected by the superhero Batman is known as Gotham City.",
                    Description = "Description for sample quiz source 2",
                    Category = "Science",
                    CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    IsActive = true
                }
            );

        modelBuilder.Entity<Quiz>().HasData(
                new Quiz
                {
                    Id = sampleQuizId,
                    UserId = basicUser.Id,
                    Title = "Sample Quiz Source 1 - Küsimustik",
                    Slug = SlugHelper.GenerateSlug("Sample Quiz Source 1 - Küsimustik"),
                    Category = "General Knowledge",
                    QuizSourceId = quizSource1Id, // Connected to first quiz source
                    CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    Variant = 1
                }
            );

        modelBuilder.Entity<Question>().HasData(
                new Question
                {
                    Id = question1Id,
                    Text = "In which year did the Titanic sink?",
                    Explanation = "The Titanic sank in 1912 after hitting an iceberg during its maiden voyage from Southampton to New York City.",
                    OrderNo = 1,
                    QuizId = sampleQuizId
                },
                new Question
                {
                    Id = question2Id,
                    Text = "What is the capital of Australia?",
                    Explanation = "The capital of Australia is Canberra, which was selected as a compromise location between the two larger cities, Sydney and Melbourne.",
                    OrderNo = 2,
                    QuizId = sampleQuizId
                }
            );

        modelBuilder.Entity<Answer>().HasData(
                // Answers for Question 1 (Titanic)
                new Answer { Id = Guid.Parse("00000000-0000-0000-0000-000000000011"), Text = "1910", IsCorrect = false, QuestionId = question1Id },
                new Answer { Id = Guid.Parse("00000000-0000-0000-0000-000000000012"), Text = "1912", IsCorrect = true, QuestionId = question1Id },
                new Answer { Id = Guid.Parse("00000000-0000-0000-0000-000000000013"), Text = "1914", IsCorrect = false, QuestionId = question1Id },
                new Answer { Id = Guid.Parse("00000000-0000-0000-0000-000000000014"), Text = "1916", IsCorrect = false, QuestionId = question1Id },

                // Answers for Question 2 (Australia capital)
                new Answer { Id = Guid.Parse("00000000-0000-0000-0000-000000000021"), Text = "Sydney", IsCorrect = false, QuestionId = question2Id },
                new Answer { Id = Guid.Parse("00000000-0000-0000-0000-000000000022"), Text = "Melbourne", IsCorrect = false, QuestionId = question2Id },
                new Answer { Id = Guid.Parse("00000000-0000-0000-0000-000000000023"), Text = "Canberra", IsCorrect = true, QuestionId = question2Id },
                new Answer { Id = Guid.Parse("00000000-0000-0000-0000-000000000024"), Text = "Perth", IsCorrect = false, QuestionId = question2Id }
            );
    }
}
