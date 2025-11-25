using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace RecallApi.Models.Classes;

public class Quiz
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Title { get; set; } = "";

    public string Category { get; set; } = "";

    public string Slug { get; set; } = "";

    [Required]
    public ICollection<Question> Questions { get; set; } = [];

    public Guid QuizSourceId { get; set; }

    [JsonIgnore]
    public QuizSourceDocument? QuizSource { get; set; }

    public Guid? UserId { get; set; }

    public User? User { get; set; }

    [Required]
    public DateTime? CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    public DateTime? DeletedAt { get; set; }

    public int Variant { get; set; }

    public bool? IsActive { get; set; } = true;
}
