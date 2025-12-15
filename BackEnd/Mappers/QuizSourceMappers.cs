using RecallApi.Dtos;
using RecallApi.Models.Classes;

namespace RecallApi.Mappers;

public static class QuizSourceMappers
{
    public static QuizSourceDto ToQuizSourceDto(this QuizSource quizSource) =>
        new QuizSourceDto
        {
            Id = quizSource.Id,
            Title = quizSource.Title,
            Slug = quizSource.Slug,
            Content = quizSource.Content,
            Description = quizSource.Description,
            Category = quizSource.Category,
            UserId = quizSource.UserId,
            CreatedAt = quizSource.CreatedAt,
            UpdatedAt = quizSource.UpdatedAt,
            IsActive = quizSource.IsActive
        };

}