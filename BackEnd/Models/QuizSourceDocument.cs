using System.ComponentModel.DataAnnotations;

namespace RecallApi.Models;

public class QuizSourceDocument
{
  [Key]
  public int Id { get; set; }

  [Required]
  [MaxLength(255)]
  public string Title { get; set; } = string.Empty;

  [Required]
  public string Content { get; set; } = string.Empty;

  [MaxLength(500)]
  public string? Description { get; set; }

  public string Category { get; set; } = string.Empty;

  [Required]
  public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

  public DateTime? UpdatedAt { get; set; }

  public bool IsActive { get; set; } = true;
}