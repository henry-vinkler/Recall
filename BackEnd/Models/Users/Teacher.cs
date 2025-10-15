using System.ComponentModel.DataAnnotations;

namespace RecallApi.Models;

public class Teacher
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [MaxLength(255)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(255)]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    [Required]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<QuizSourceDocument> QuizSources { get; set; } = new List<QuizSourceDocument>();

    public ICollection<Quiz> Quizzes { get; set; } = new List<Quiz>();
}
