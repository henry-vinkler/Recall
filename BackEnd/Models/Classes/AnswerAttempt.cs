using System.ComponentModel.DataAnnotations;

namespace RecallApi.Models.Classes;

public class AnswerAttempt
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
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
    [Required]
    public Guid QuestionId { get; set; }
    [Required]
    public Guid AnswerId { get; set; }
    [Required]
    public Guid UserId { get; set; }
    public bool? IsCorrect { get; set; }
>>>>>>> 570a022 (WIP: feat: backend part done)
    [Required]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Required]
    public Guid QuizSessionId { get; set; }
<<<<<<< HEAD

=======
>>>>>>> 570a022 (WIP: feat: backend part done)
    public QuizSession? QuizSession { get; set; }
}