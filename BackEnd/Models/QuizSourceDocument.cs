using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace RecallApi.Models;

public class QuizSourceDocument
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [MaxLength(255)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(100)]
    public string Slug { get; set; } = string.Empty;

    [Required]
    public string Content { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    public string Category { get; set; } = string.Empty;

    public Guid? TeacherId { get; set; }

    public Teacher? Teacher { get; set; }

    [Required]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    public bool IsActive { get; set; } = true;
}