using System.ComponentModel.DataAnnotations;

namespace RecallApi.Models.Classes;

public class QuizSession
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    [Required]
    public Guid QuizId { get; set; }
    [Required, MaxLength(255)]
    public string QuizTitle { get; set; } = string.Empty;
    [Required]
    public Guid UserId { get; set; }
    [Required]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? EndedAt { get; set; }

    public ICollection<AnswerAttempt> AnswerAttempts { get; set; } = new List<AnswerAttempt>();
}