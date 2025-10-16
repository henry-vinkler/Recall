namespace RecallApi.Dtos;

public class QuizDto
{
    public Guid QuizId { get; set; }
    public string Title { get; set; } = string.Empty;
    public List<QuestionDto> Questions { get; set; } = new();
}