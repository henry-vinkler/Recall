using System.ComponentModel.DataAnnotations;

namespace RecallApi.Dtos;

public class GenerateQuizRequest
{
    [Required]
    public Guid QuizSourceId { get; set; }
    public int QuestionCount { get; set; } = 5;
    public int? Difficulty { get; set; }
    public string? Language { get; set; }
    public double? Creativity { get; set; }
    public Guid? QuizId { get; set; } = null;
    public string? Slug { get; set; } = null;
    public int? Variant { get; set; } = null;
}
