namespace RecallApi.Dtos;

public class QuestionDto
{
    public Guid QuestionId { get; set; }
    public string Text { get; set; } = string.Empty;
    public List<AnswerDto> Options { get; set; } = new();
}