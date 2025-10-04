using System.Text.Json.Serialization;

namespace RecallApi.Models;

public class Question
{
    [JsonIgnore]
    public int Id { get; set; }
    public string Text { get; set; }

    public ICollection<Answer> Answers { get; set; }

    [JsonIgnore]
    public int QuestionnaireId { get; set; }
    [JsonIgnore]
    public Questionnaire Questionnaire { get; set; }
}