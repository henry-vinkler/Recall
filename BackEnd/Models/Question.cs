using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace RecallApi.Models;

public class Question
{
    [Key]
    public int Id { get; set; }

    public string Text { get; set; }

    public ICollection<Answer> Answers { get; set; }

    public int QuizId { get; set; }

    [JsonIgnore]
    public Quiz Quiz { get; set; }
}