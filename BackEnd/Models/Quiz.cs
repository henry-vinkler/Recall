using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace RecallApi.Models;

public class Quiz
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Title { get; set; }

    public string Slug { get; set; }

    [Required]
    public ICollection<Question> Questions { get; set; }

    public Guid QuizSourceId { get; set; }

    [Required]
    [JsonIgnore]
    public QuizSourceDocument? QuizSource { get; set; }

    [Required]
    public DateTime? CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }
}