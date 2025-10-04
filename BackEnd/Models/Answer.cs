using System.Text.Json.Serialization;

namespace RecallApi.Models;

public class Answer
{
    [JsonIgnore]
    public int Id { get; set; }
    public string Text { get; set; }
    public bool IsCorrect { get; set; }

    [JsonIgnore]
    public int QuestionId { get; set; }
    [JsonIgnore]
    public Question Question { get; set; }
}