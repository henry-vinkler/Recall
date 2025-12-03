using RecallApi.Dtos;
using RecallApi.Models.Classes;

namespace RecallApi.Interfaces;

public interface IQuestionGenerator
{
    Task<(string Title, ICollection<Question> Questions)> GenerateQuestionsAsync(
        QuizSourceDocument source,
        GenerateQuizRequest payload,
        CancellationToken cancellationToken = default);
}
