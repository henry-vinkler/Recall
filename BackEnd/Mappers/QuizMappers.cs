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
            Title = quiz.Title,
            Category = quiz.Category ?? string.Empty,
            Questions = quiz.Questions
                .Select(ToQuestionDto)
                .ToList()
        };
    }

    private static QuestionDto ToQuestionDto(Question question)
    {
        return new QuestionDto
        {
            Id = question.Id,
            Text = question.Text,
            Options = question.Answers
                .Take(AnswerLabels.Length)
                .Select((answer, index) => new AnswerDto
                {
                    Id = answer.Id,
                    Label = AnswerLabels[index],
                    Text = answer.Text
                })
                .ToList()
        };
    }
}