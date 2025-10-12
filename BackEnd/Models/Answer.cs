using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace RecallApi.Models;

public class Answer
{
    [Key]
    public int Id { get; set; }

    public string Text { get; set; }

    public bool IsCorrect { get; set; }

    public int QuestionId { get; set; }

    [Required]
    [JsonIgnore]
    public Question Question { get; set; }
}