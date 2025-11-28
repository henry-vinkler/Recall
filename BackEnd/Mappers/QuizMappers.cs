using RecallApi.Dtos;
using RecallApi.Models.Classes;

namespace RecallApi.Mappers;

public static class QuizMappers
{
    private static readonly string[] AnswerLabels = ["A", "B", "C", "D"];

    public static QuizDto ToQuizDto(this Quiz quiz)
    {
        return new QuizDto
        {
            Id = quiz.Id,
            QuizSourceId = quiz.QuizSourceId,
            UserId = quiz.UserId,
            Title = quiz.Title,
            Category = quiz.Category,
            Slug = quiz.Slug,
            Questions = [.. quiz.Questions.Select(ToQuestionDto)],
            CreatedAt = quiz.CreatedAt,
            UpdatedAt = quiz.UpdatedAt,
            Variant = quiz.Variant
        };
    }

    private static QuestionDto ToQuestionDto(Question question)
    {
        return new QuestionDto
        {
            Id = question.Id,
            QuizId = question.QuizId,
            Text = question.Text,
            OrderNo = question.OrderNo,
            Explanation = question.Explanation,
            Answers = [.. question.Answers
                .Take(AnswerLabels.Length)
                .Select((answer, index) => new AnswerDto
                {
                    Id = answer.Id,
                    Label = AnswerLabels[index],
                    Text = answer.Text,
                    IsCorrect = answer.IsCorrect,
                    QuestionId = answer.QuestionId
                })]
        };
    }

    public static QuizAttemptDto ToQuizAttemptDto(this Quiz quiz)
    {
        return new QuizAttemptDto
        {
            Id = quiz.Id,
            Title = quiz.Title,
            Category = quiz.Category,
            Questions = [.. quiz.Questions.Select(ToQuestionAttemptDto)]
        };
    }

    private static QuestionAttemptDto ToQuestionAttemptDto(Question question)
    {
        return new QuestionAttemptDto
        {
            Id = question.Id,
            Text = question.Text,
            OrderNo = question.OrderNo,
            Options = [.. question.Answers
                .Take(AnswerLabels.Length)
                .Select((answer, index) => new AnswerAttemptDto
                {
                    Id = answer.Id,
                    Label = AnswerLabels[index],
                    Text = answer.Text
                })]
        };
    }

}