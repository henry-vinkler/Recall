using System.ComponentModel.DataAnnotations;

namespace RecallApi.Dtos;

public class GenerateQuizRequest
{
    [Required]
    public Guid QuizSourceId { get; set; }
    public int QuestionCount { get; set; } = 5;
}