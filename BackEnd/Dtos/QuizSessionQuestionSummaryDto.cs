namespace RecallApi.Dtos;

public class QuizSessionQuestionSummaryDto
{
    public Guid QuestionId { get; set; }
    public string QuestionText { get; set; } = "";
    public bool IsCorrect { get; set; }
    public string SelectedAnswerText { get; set; } = "";
    public string CorrectAnswerText { get; set; } = "";
}