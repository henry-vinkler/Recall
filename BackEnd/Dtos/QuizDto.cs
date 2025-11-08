namespace RecallApi.Dtos;

public class QuizDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public List<QuestionDto> Questions { get; set; } = [];
    public string Category { get; set; } = string.Empty;
}