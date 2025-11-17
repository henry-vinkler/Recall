using RecallApi.Dtos;
using RecallApi.Models.Classes;

namespace RecallApi.Services;

public interface IQuestionGenerator
{
    Task<ICollection<Question>> GenerateQuestionsAsync(
        QuizSourceDocument source,
        GenerateQuizRequest payload,
        CancellationToken cancellationToken = default);
}
