using RecallApi.Models.Classes;

namespace RecallApi.Mappers;

public static class QuizSessionMappers
{
    public static StartQuizSessionResponse ToStartResponse(this QuizSession s) =>
        new() { SessionId = s.Id, CreatedAt = s.CreatedAt };
}