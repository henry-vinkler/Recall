using System.ComponentModel.DataAnnotations;

namespace RecallApi.Models.Classes;

public class QuizSourceDocument
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [MaxLength(255)]
    public string Title { get; set; } = "";

    [MaxLength(100)]
    public string Slug { get; set; } = "";

    [Required]
    public string Content { get; set; } = "";

    [MaxLength(500)]
    public string? Description { get; set; }

    public string Category { get; set; } = "";

    public Guid? UserId { get; set; }

    public User? User { get; set; }

    [Required]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    public bool IsActive { get; set; } = true;
}
