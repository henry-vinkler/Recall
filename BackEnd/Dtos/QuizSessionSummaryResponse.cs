namespace RecallApi.Dtos;

public class QuizSessionSummaryResponse
{
    public Guid SessionId { get; set; }
    public Guid QuizId { get; set; }
    public string QuizTitle { get; set; } = "";
    public int TotalQuestions { get; set; }
    public int CorrectAnswers { get; set; }
    public int IncorrectAnswers { get; set; }
    public double CorrectPercentage { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime? EndedAt { get; set; }
    public double DurationSeconds { get; set; }
    public int RetryCount { get; set; }

    public List<QuizSessionQuestionSummaryDto> Questions { get; set; } = [];
}
