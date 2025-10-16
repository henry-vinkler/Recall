namespace RecallApi.Dtos;

public class AnswerDto
{
    public Guid AnswerId { get; set; }
    public string Label { get; set; } = string.Empty; // "A","B","C","D"
    public string Text { get; set; } = string.Empty;
}