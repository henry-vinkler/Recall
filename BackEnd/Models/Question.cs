using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace RecallApi.Models;

public class Question
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Text { get; set; }

    [Required]
    public ICollection<Answer> Answers { get; set; }

    public Guid QuizId { get; set; }

    [Required]
    [JsonIgnore]
    public Quiz Quiz { get; set; }
}