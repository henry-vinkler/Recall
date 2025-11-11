namespace RecallApi.Dtos;

public class AnswerDto
{
    public Guid Id { get; set; }
    public string Label { get; set; } = ""; // "A","B","C","D"
    public string Text { get; set; } = "";
}