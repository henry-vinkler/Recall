namespace RecallApi.Dtos;

public class AnswerAttemptDto
{
    public Guid Id { get; set; }
    public string Label { get; set; } = ""; // "A","B","C","D"
    public string Text { get; set; } = "";
}
