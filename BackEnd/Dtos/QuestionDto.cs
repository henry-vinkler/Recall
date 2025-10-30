namespace RecallApi.Dtos;

public class QuestionDto
{
    public Guid Id { get; set; }
    public string Text { get; set; } = string.Empty;
    public List<AnswerDto> Options { get; set; } = [];
}