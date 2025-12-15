using RecallApi.Dtos;
using RecallApi.Models.Classes;

namespace RecallApi.Mappers;

public static class QuizSessionMappers
{
    public static StartQuizSessionResponse ToStartResponse(this QuizSession s) =>
        new() { SessionId = s.Id, CreatedAt = s.CreatedAt };

    public static QuizSessionSummaryResponse ToSummaryDto(this QuizSession s)
    {
        var quiz = s.Quiz;
        var questions = quiz?.Questions ?? new List<Question>();
        var totalQuestions = questions.Count;
        var correctAnswers = s.AnswerAttempts.Count(a => a.IsCorrect == true);
        var incorrectAnswers = totalQuestions - correctAnswers;
        var startedAt = s.CreatedAt;
        var lastAttempt = s.AnswerAttempts
            .OrderByDescending(a => a.CreatedAt)
            .FirstOrDefault();

        DateTime? endedAt = s.EndedAt ?? lastAttempt?.CreatedAt;
        var durationSeconds = endedAt.HasValue
            ? (endedAt.Value - startedAt).TotalSeconds
            : 0;

        var questionSummaries = questions
            .Select(q =>
            {
                var attempt = s.AnswerAttempts
                    .FirstOrDefault(a => a.QuestionId == q.Id);

                return new QuizSessionQuestionSummaryDto
                {
                    QuestionId = q.Id,
                    QuestionText = q.Text,
                    IsCorrect = attempt?.IsCorrect == true,
                    SelectedAnswerText = attempt?.SelectedAnswer?.Text ?? "",
                    CorrectAnswerText = q.Answers
                        .FirstOrDefault(a => a.IsCorrect)?.Text ?? ""
                };
            })
            .ToList();

        var correctPercentage = totalQuestions == 0
            ? 0
            : (double)correctAnswers / totalQuestions * 100;

        return new QuizSessionSummaryResponse
        {
            SessionId = s.Id,
            QuizId = s.QuizId,
            QuizTitle = s.QuizTitle,
            TotalQuestions = totalQuestions,
            CorrectAnswers = correctAnswers,
            IncorrectAnswers = incorrectAnswers,
            CorrectPercentage = Math.Round(correctPercentage, 2),
            StartedAt = startedAt,
            EndedAt = endedAt,
            RetryCount = s.RetryCount,
            DurationSeconds = durationSeconds,
            Questions = questionSummaries
        };
    }
}