using System.ComponentModel.DataAnnotations;

namespace RecallApi.Models.Classes;

public class QuizSession
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
<<<<<<< HEAD
<<<<<<< HEAD

    [Required]
    public Guid QuizId { get; set; }

    public Quiz? Quiz { get; set; }

    [Required, MaxLength(255)]
    public string QuizTitle { get; set; } = "";

    [Required]
    public Guid UserId { get; set; }

    public User? User { get; set; }

    [Required]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    public DateTime? EndedAt { get; set; }

    public ICollection<AnswerAttempt> AnswerAttempts { get; set; } = [];
=======
=======

>>>>>>> 21b970d (fix: small refactoring and renaming in AnswerAttempt.cs and QuizSession.cs; UpdatedAt added to QuizSession.cs; navigational properties added to QuizSession.cs, AnswerAttempt.cs, Question.cs and Answer.cs; relationship for AnswerAttempt and QuizSession updated in DataContext; QuizSession.ts now represents QuizSession.cs instead of Quiz.cs; QuizSessionsStore.ts now uses both Quiz.ts and QuizSession.ts depending on which is needed.)
    [Required]
    public Guid QuizId { get; set; }

    public Quiz? Quiz { get; set; }

    [Required, MaxLength(255)]
    public string QuizTitle { get; set; } = "";

    [Required]
    public Guid UserId { get; set; }

    public User? User { get; set; }

    [Required]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    public DateTime? EndedAt { get; set; }

<<<<<<< HEAD
    public ICollection<AnswerAttempt> AnswerAttempts { get; set; } = new List<AnswerAttempt>();
>>>>>>> 570a022 (WIP: feat: backend part done)
=======
    public ICollection<AnswerAttempt> AnswerAttempts { get; set; } = [];
>>>>>>> 82d6e13 (fix: fixes from merge request comments applied for backend.)
}