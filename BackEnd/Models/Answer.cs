using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace RecallApi.Models;

public class Answer
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Text { get; set; }

    public bool IsCorrect { get; set; }

    public Guid QuestionId { get; set; }

    [Required]
    [JsonIgnore]
    public Question Question { get; set; }
}