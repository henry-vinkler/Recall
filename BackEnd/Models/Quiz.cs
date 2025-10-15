using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace RecallApi.Models;

public class Quiz
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Title { get; set; } = string.Empty;

    public string Slug { get; set; } = string.Empty;

    [Required]
    public ICollection<Question> Questions { get; set; } = new List<Question>();

    public Guid QuizSourceId { get; set; }

    [JsonIgnore]
    public QuizSourceDocument? QuizSource { get; set; }

    public Guid? TeacherId { get; set; }

    public Teacher? Teacher { get; set; }

    [Required]
    public DateTime? CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }
}