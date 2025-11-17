using System.ComponentModel.DataAnnotations;

namespace RecallApi.Models.Classes;

public class AnswerAttempt
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
<<<<<<< HEAD
<<<<<<< HEAD

    [Required]
    public Guid QuestionId { get; set; }

    public Question? Question { get; set; }

    [Required]
    public Guid SelectedAnswerId { get; set; }

    public Answer? SelectedAnswer { get; set; }

    [Required]
    public Guid UserId { get; set; }

    public bool? IsCorrect { get; set; }

=======
    [Required]
    public Guid QuizId { get; set; }
=======

>>>>>>> 21b970d (fix: small refactoring and renaming in AnswerAttempt.cs and QuizSession.cs; UpdatedAt added to QuizSession.cs; navigational properties added to QuizSession.cs, AnswerAttempt.cs, Question.cs and Answer.cs; relationship for AnswerAttempt and QuizSession updated in DataContext; QuizSession.ts now represents QuizSession.cs instead of Quiz.cs; QuizSessionsStore.ts now uses both Quiz.ts and QuizSession.ts depending on which is needed.)
    [Required]
    public Guid QuestionId { get; set; }

    public Question? Question { get; set; }

    [Required]
    public Guid SelectedAnswerId { get; set; }

    public Answer? SelectedAnswer { get; set; }

    [Required]
    public Guid UserId { get; set; }

    public bool? IsCorrect { get; set; }
<<<<<<< HEAD
>>>>>>> 570a022 (WIP: feat: backend part done)
=======

>>>>>>> 21b970d (fix: small refactoring and renaming in AnswerAttempt.cs and QuizSession.cs; UpdatedAt added to QuizSession.cs; navigational properties added to QuizSession.cs, AnswerAttempt.cs, Question.cs and Answer.cs; relationship for AnswerAttempt and QuizSession updated in DataContext; QuizSession.ts now represents QuizSession.cs instead of Quiz.cs; QuizSessionsStore.ts now uses both Quiz.ts and QuizSession.ts depending on which is needed.)
    [Required]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Required]
    public Guid QuizSessionId { get; set; }
<<<<<<< HEAD
<<<<<<< HEAD

=======
>>>>>>> 570a022 (WIP: feat: backend part done)
=======

>>>>>>> 21b970d (fix: small refactoring and renaming in AnswerAttempt.cs and QuizSession.cs; UpdatedAt added to QuizSession.cs; navigational properties added to QuizSession.cs, AnswerAttempt.cs, Question.cs and Answer.cs; relationship for AnswerAttempt and QuizSession updated in DataContext; QuizSession.ts now represents QuizSession.cs instead of Quiz.cs; QuizSessionsStore.ts now uses both Quiz.ts and QuizSession.ts depending on which is needed.)
    public QuizSession? QuizSession { get; set; }
}