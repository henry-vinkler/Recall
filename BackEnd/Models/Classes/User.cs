using System.ComponentModel.DataAnnotations;
using RecallApi.Models.Enums;

namespace RecallApi.Models.Classes;

public class User
{
    [Required]
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [MaxLength(255)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [MaxLength(255)]
    public string LastName { get; set; } = string.Empty;

    [Required]
    [MaxLength(255)]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    public ICollection<QuizSourceDocument> QuizSources { get; set; } = [];

    public ICollection<Quiz> Quizzes { get; set; } = [];

    public UserRole Role { get; set; } = UserRole.Basic;

    //TBA
    //public ICollection<Group> Groups { get; set; } = [];

    //public ICollection<QuizSession> QuizSessions { get; set; } = [];

    [Required]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    public bool IsActive { get; set; } = true;
}
