using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace RecallApi.Models.Classes;

public class Answer
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Text { get; set; } = "";

    public bool IsCorrect { get; set; }

    public Guid QuestionId { get; set; }

    [JsonIgnore]
    public Question? Question { get; set; }

    public ICollection<AnswerAttempt> AnswerAttempts { get; set; } = [];
}
