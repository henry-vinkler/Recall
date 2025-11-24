using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace RecallApi.Models.Classes;

public class Question
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Text { get; set; } = "";

    public int OrderNo { get; set; }

    [Required]
    public ICollection<Answer> Answers { get; set; } = new List<Answer>();

    public string Explanation { get; set; } = "";

    public Guid QuizId { get; set; }

    [JsonIgnore]
    public Quiz? Quiz { get; set; }

    public ICollection<AnswerAttempt> AnswerAttempts { get; set; } = [];
}
