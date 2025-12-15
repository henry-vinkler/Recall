using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using RecallApi.Models.Enums;

namespace RecallApi.Models.Classes;

public class User
{
    [Required]
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [MaxLength(255)]
    public string FirstName { get; set; } = "";

    [Required]
    [MaxLength(255)]
    public string LastName { get; set; } = "";

    [Required]
    [MaxLength(50)]
    public string Username { get; set; } = "";

    [Required]
    [MaxLength(255)]
    [EmailAddress]
    public string Email { get; set; } = "";

    [Required]
    public string PasswordHash { get; set; } = "";

    [MaxLength(20)]
    public string AuthProvider { get; set; } = "Email";

    public bool IsEmailVerified { get; set; } = false;

    public string? ProviderUserId { get; set; }

    public ICollection<QuizSource> QuizSources { get; set; } = [];

    public ICollection<Quiz> Quizzes { get; set; } = [];

    public UserRole Role { get; set; } = UserRole.Student;

    [JsonIgnore]
    public ICollection<Group> Groups { get; set; } = [];

    [JsonIgnore]
    public ICollection<Group> OwnedGroups { get; set; } = [];

    public ICollection<QuizSession> QuizSessions { get; set; } = [];

    [Required]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    public bool IsActive { get; set; } = true;
}
