namespace RecallApi.Dtos;

public class AnswerDto
{
    public Guid Id { get; set; }
    public Guid QuestionId { get; set; }
    public string Label { get; set; } = ""; // "A","B","C","D"
    public string Text { get; set; } = "";
    public bool IsCorrect { get; set; }
}
