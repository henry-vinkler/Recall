using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RecallApi.Models.Classes;

public class QuizSession
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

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

    [NotMapped]
    public int RetryCount { get; set; }
}