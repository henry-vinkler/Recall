using RecallApi.Dtos;
using RecallApi.Interfaces;
using RecallApi.Models.Classes;
using RecallApi.Utils;

namespace RecallApi.Services.QuizGeneration;

public class QuizGenerator(IQuestionGenerator questionGenerator)
{
    private readonly IQuestionGenerator _questionGenerator = questionGenerator;

    public async Task<Quiz> GenerateQuiz(QuizSourceDocument source, GenerateQuizRequest payload,
        CancellationToken cancellationToken = default)
    {
        bool isManualDraft = payload.QuestionCount <= 0;
        var quizId = payload.QuizId ?? Guid.NewGuid();
        string title;
        ICollection<Question> questions;

        if (isManualDraft)
        {
            title = source.Title;
            questions = CreateEmptyDraftQuestions();
        }
        else
        {
            (title, questions) = await _questionGenerator.GenerateQuestionsAsync(source, payload, cancellationToken);
        }

        string category = source.Category;
        string slug = string.IsNullOrEmpty(payload.Slug) ? SlugHelper.GenerateSlug(title) : payload.Slug;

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

    private static ICollection<Question> CreateEmptyDraftQuestions()
    {
        return new List<Question>
        {
            new()
            {
                Text = "",
                Explanation = "",
                Answers = CreateEmptyAnswers()
            }
        };
    }
    private static List<Answer> CreateEmptyAnswers()
    {
        return new List<Answer>
        {
            new() { Text = "", IsCorrect = true },
            new() { Text = "", IsCorrect = false },
            new() { Text = "", IsCorrect = false },
            new() { Text = "", IsCorrect = false }
        };
    }
}
