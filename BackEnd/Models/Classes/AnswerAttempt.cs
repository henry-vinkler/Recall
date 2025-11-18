using System.ComponentModel.DataAnnotations;

namespace RecallApi.Models.Classes;

public class AnswerAttempt
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    public Guid QuestionId { get; set; }

    public Question? Question { get; set; }

    [Required]
    public Guid SelectedAnswerId { get; set; }

    public Answer? SelectedAnswer { get; set; }

    [Required]
    public Guid UserId { get; set; }

    public bool? IsCorrect { get; set; }

    [Required]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Required]
    public Guid QuizSessionId { get; set; }

    public QuizSession? QuizSession { get; set; }
}