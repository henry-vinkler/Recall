using Microsoft.EntityFrameworkCore;
using RecallApi.Models.Classes;
<<<<<<< HEAD
<<<<<<< HEAD
using RecallApi.Models.Enums;
=======
<<<<<<< HEAD
>>>>>>> 570a022 (WIP: feat: backend part done)
using RecallApi.Services;
=======
=======
>>>>>>> ec608eb (fix: now the issue-related code works with the auth system + useless seeded user-related data from older commits removed from DataContext + fetching moved to quizSessionsStore)
using RecallApi.Models.Enums;
using RecallApi.Services;
using RecallApi.Utils;

namespace RecallApi.Data;

public class DataContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<User> Users { get; set; }
    public DbSet<QuizSourceDocument> QuizSource { get; set; }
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

        modelBuilder.Entity<QuizSourceDocument>()
            .Property(x => x.Id)
            .ValueGeneratedOnAdd();

        modelBuilder.Entity<QuizSourceDocument>()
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
<<<<<<< HEAD
<<<<<<< HEAD
=======
>>>>>>> 21b970d (fix: small refactoring and renaming in AnswerAttempt.cs and QuizSession.cs; UpdatedAt added to QuizSession.cs; navigational properties added to QuizSession.cs, AnswerAttempt.cs, Question.cs and Answer.cs; relationship for AnswerAttempt and QuizSession updated in DataContext; QuizSession.ts now represents QuizSession.cs instead of Quiz.cs; QuizSessionsStore.ts now uses both Quiz.ts and QuizSession.ts depending on which is needed.)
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

<<<<<<< HEAD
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
                  .WithMany()
                  .HasForeignKey(a => a.QuestionId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(a => a.SelectedAnswer)
                  .WithMany()
                  .HasForeignKey(a => a.SelectedAnswerId)
                  .OnDelete(DeleteBehavior.Restrict);
        });
=======
=======
>>>>>>> 21b970d (fix: small refactoring and renaming in AnswerAttempt.cs and QuizSession.cs; UpdatedAt added to QuizSession.cs; navigational properties added to QuizSession.cs, AnswerAttempt.cs, Question.cs and Answer.cs; relationship for AnswerAttempt and QuizSession updated in DataContext; QuizSession.ts now represents QuizSession.cs instead of Quiz.cs; QuizSessionsStore.ts now uses both Quiz.ts and QuizSession.ts depending on which is needed.)
            entity.HasMany(s => s.AnswerAttempts)
                  .WithOne(a => a.QuizSession!)
                  .HasForeignKey(a => a.QuizSessionId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

<<<<<<< HEAD
>>>>>>> 570a022 (WIP: feat: backend part done)
=======
        modelBuilder.Entity<AnswerAttempt>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.HasIndex(e => e.QuizSessionId);
            entity.HasIndex(e => e.QuestionId);
            entity.HasIndex(e => e.SelectedAnswerId);

            entity.HasOne(a => a.Question)
                  .WithMany()
                  .HasForeignKey(a => a.QuestionId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(a => a.SelectedAnswer)
                  .WithMany()
                  .HasForeignKey(a => a.SelectedAnswerId)
                  .OnDelete(DeleteBehavior.Restrict);
        });
>>>>>>> 21b970d (fix: small refactoring and renaming in AnswerAttempt.cs and QuizSession.cs; UpdatedAt added to QuizSession.cs; navigational properties added to QuizSession.cs, AnswerAttempt.cs, Question.cs and Answer.cs; relationship for AnswerAttempt and QuizSession updated in DataContext; QuizSession.ts now represents QuizSession.cs instead of Quiz.cs; QuizSessionsStore.ts now uses both Quiz.ts and QuizSession.ts depending on which is needed.)


        var basicUser = new User
        {
            Id = Guid.Parse("00000000-0000-0000-0000-000000000001"),
            FirstName = "Aadu",
            LastName = "Metsataga",
            Username = "basic",
            Email = "basic@example.com",
            PasswordHash = new PasswordHashingService().HashPassword("asdf1234!"),
            CreatedAt = DateTime.UtcNow
        };

        modelBuilder.Entity<User>().HasData(basicUser);

        var quizSource1Id = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var quizSource2Id = Guid.Parse("22222222-2222-2222-2222-222222222222");
        var sampleQuizId = Guid.Parse("33333333-3333-3333-3333-333333333333");
        var question1Id = Guid.Parse("44444444-4444-4444-4444-444444444444");
        var question2Id = Guid.Parse("55555555-5555-5555-5555-555555555555");

        modelBuilder.Entity<QuizSourceDocument>().HasData(
                new QuizSourceDocument
                {
                    Id = quizSource1Id,
                    UserId = basicUser.Id,
                    Title = "Sample Quiz Source 1",
                    Slug = SlugHelper.GenerateSlug("Sample Quiz Source 1"),
                    Content = "General knowledge covers a wide range of topics. For instance, in history, the famous ship Titanic sank on its maiden voyage in the year 1912. In geography, a common point of confusion is the capital of Australia, which is actually Canberra, not the more populous city of Sydney. Science provides many facts, such as the chemical symbol for gold being Au, derived from its Latin name 'aurum'. Moving to the arts, the iconic Mona Lisa, known for its enigmatic smile, was painted by the Italian Renaissance artist Leonardo da Vinci. Finally, in the realm of pop culture, the dark and gritty fictional metropolis protected by the superhero Batman is known as Gotham City.",
                    Description = "General knowledge test material covering history, geography, science, arts, and pop culture",
                    Category = "General Knowledge",
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                },
                new QuizSourceDocument
                {
                    Id = quizSource2Id,
                    UserId = basicUser.Id,
                    Title = "Sample Quiz Source 2",
                    Slug = SlugHelper.GenerateSlug("Sample Quiz Source 2"),
                    Content = "General knowledge covers a wide range of topics. For instance, in history, the famous ship Titanic sank on its maiden voyage in the year 1912. In geography, a common point of confusion is the capital of Australia, which is actually Canberra, not the more populous city of Sydney. Science provides many facts, such as the chemical symbol for gold being Au, derived from its Latin name 'aurum'. Moving to the arts, the iconic Mona Lisa, known for its enigmatic smile, was painted by the Italian Renaissance artist Leonardo da Vinci. Finally, in the realm of pop culture, the dark and gritty fictional metropolis protected by the superhero Batman is known as Gotham City.",
                    Description = "Description for sample quiz source 2",
                    Category = "Science",
                    CreatedAt = DateTime.UtcNow,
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
                    QuizSourceId = quizSource1Id, // Connected to first quiz source
                    CreatedAt = DateTime.UtcNow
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
                new Answer { Id = Guid.NewGuid(), Text = "1910", IsCorrect = false, QuestionId = question1Id },
                new Answer { Id = Guid.NewGuid(), Text = "1912", IsCorrect = true, QuestionId = question1Id },
                new Answer { Id = Guid.NewGuid(), Text = "1914", IsCorrect = false, QuestionId = question1Id },
                new Answer { Id = Guid.NewGuid(), Text = "1916", IsCorrect = false, QuestionId = question1Id },

                // Answers for Question 2 (Australia capital)
                new Answer { Id = Guid.NewGuid(), Text = "Sydney", IsCorrect = false, QuestionId = question2Id },
                new Answer { Id = Guid.NewGuid(), Text = "Melbourne", IsCorrect = false, QuestionId = question2Id },
                new Answer { Id = Guid.NewGuid(), Text = "Canberra", IsCorrect = true, QuestionId = question2Id },
                new Answer { Id = Guid.NewGuid(), Text = "Perth", IsCorrect = false, QuestionId = question2Id }
            );
    }
}