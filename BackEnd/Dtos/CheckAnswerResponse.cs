namespace RecallApi.Dtos;

public record CheckAnswerResponse(
    Guid CorrectAnswerId,
    string Explanation
);
