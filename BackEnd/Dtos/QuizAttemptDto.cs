namespace RecallApi.Dtos;

public class QuizAttemptDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = "";
    public string Category { get; set; } = "";
    public List<QuestionAttemptDto> Questions { get; set; } = [];
}
