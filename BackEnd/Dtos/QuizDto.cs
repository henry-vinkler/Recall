namespace RecallApi.Dtos;

public class QuizDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = "";
    public string Category { get; set; } = "";
    public List<QuestionDto> Questions { get; set; } = [];
}