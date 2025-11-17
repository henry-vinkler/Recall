using RecallApi.Dtos;
using RecallApi.Models.Classes;

namespace RecallApi.Interfaces;

public interface IQuestionGenerator
{
    Task<ICollection<Question>> GenerateQuestionsAsync(
        QuizSourceDocument source,
        GenerateQuizRequest payload,
        CancellationToken cancellationToken = default);
}
