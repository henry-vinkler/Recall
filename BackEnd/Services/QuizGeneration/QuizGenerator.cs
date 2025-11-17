using RecallApi.Dtos;
using RecallApi.Models.Classes;
using RecallApi.Utils;

namespace RecallApi.Services;

public class QuizGenerator
{
    private readonly IQuestionGenerator _questionGenerator;

    public QuizGenerator(IQuestionGenerator questionGenerator)
    {
        _questionGenerator = questionGenerator;
    }

    public async Task<Quiz> GenerateQuiz(QuizSourceDocument source, GenerateQuizRequest payload,
        CancellationToken cancellationToken = default)
    {
        int questionCnt = payload.QuestionCount;
        string title = payload.Title ?? $"{source.Title} - Küsimustik";
        string category = source.Category;
        string slug = payload.Slug ?? SlugHelper.GenerateSlug(title);

        var quizId = payload.QuizId ?? Guid.NewGuid();

        var questions = await _questionGenerator.GenerateQuestionsAsync(source, payload, cancellationToken);

        int orderNo = 1;
        foreach (var question in questions)
        {
            question.QuizId = quizId;
            question.OrderNo = orderNo++;
        }

        var newQuiz = new Quiz
        {
            Id = quizId,
            Title = title,
            Slug = slug,
            Category = category,
            Questions = questions,
            QuizSourceId = source.Id,
            QuizSource = source
        };

        return newQuiz;
    }
}
