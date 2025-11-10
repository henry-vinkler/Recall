using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace RecallApi.Models.Classes;

public class Quiz
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Title { get; set; } = string.Empty;

    public string Slug { get; set; } = string.Empty;

    [Required]
    public ICollection<Question> Questions { get; set; } = new List<Question>();

    public Guid QuizSourceId { get; set; }

    public string? Category { get; set; } = string.Empty;

    [JsonIgnore]
    public QuizSourceDocument? QuizSource { get; set; }

    public Guid? UserId { get; set; }

    public User? User { get; set; }

    [Required]
    public DateTime? CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }
}