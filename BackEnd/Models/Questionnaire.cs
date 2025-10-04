using System.Text.Json.Serialization;

namespace RecallApi.Models;

public class Questionnaire
{
    [JsonIgnore]
    public int Id { get; set; }
    public string Title { get; set; }
    public ICollection<Question> Questions { get; set; }
}