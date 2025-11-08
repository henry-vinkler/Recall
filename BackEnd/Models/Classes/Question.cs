using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace RecallApi.Models.Classes;

public class Question
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Text { get; set; } = string.Empty;

    [Required]
    public ICollection<Answer> Answers { get; set; } = new List<Answer>();

    public string Explanation { get; set; } = string.Empty;

    public Guid QuizId { get; set; }

    [JsonIgnore]
    public Quiz? Quiz { get; set; }
}