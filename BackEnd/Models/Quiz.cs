using System.ComponentModel.DataAnnotations;

namespace RecallApi.Models;

public class Quiz
{
    [Key]
    public int Id { get; set; }

    public string Title { get; set; }

    public string Slug { get; set; }

    [Required]
    public ICollection<Question> Questions { get; set; }

    [Required]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }
}