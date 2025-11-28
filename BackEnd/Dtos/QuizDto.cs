namespace RecallApi.Dtos;

public class QuizDto
{
    public Guid Id { get; set; }
    public Guid QuizSourceId { get; set; }
    public Guid UserId { get; set; }
    public string Title { get; set; } = "";
    public string Category { get; set; } = "";
    public string Slug { get; set; } = "";
    public List<QuestionDto> Questions { get; set; } = [];
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public int Variant { get; set; }
}
