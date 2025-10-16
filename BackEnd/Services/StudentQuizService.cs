using RecallApi.Data.Repos;
using RecallApi.Dtos;
using RecallApi.Models;

namespace RecallApi.Services;

public class StudentQuizService(QuizRepo quizRepo)
{
    private readonly QuizRepo _quizRepo = quizRepo;

    public async Task<QuizDto?> BuildStudentQuizDtoAsync(Guid quizSourceId)
    {
        var quiz = await _quizRepo.GetByQuizSourceIdAsync(quizSourceId);
        if (quiz is null) return null;

        var dto = new QuizDto
        {
            QuizId = quiz.Id,
            Title = quiz.Title
        };

        var labels = new[] { "A", "B", "C", "D" };

        foreach (var q in quiz.Questions.OrderBy(q => q.Id))
        {
            var qDto = new QuestionDto
            {
                QuestionId = q.Id,
                Text = q.Text
            };

            int i = 0;
            foreach (var a in q.Answers.OrderBy(a => a.Id))
            {
                if (i >= labels.Length) break;
                qDto.Options.Add(new AnswerDto
                {
                    AnswerId = a.Id,
                    Label = labels[i],
                    Text = a.Text
                });
                i++;
            }

            dto.Questions.Add(qDto);
        }

        return dto;
    }

    public async Task<bool?> CheckAnswerAsync(Guid questionId, Guid answerId)
    {
        var belongs = await _quizRepo.AnswerBelongsToQuestionAsync(answerId, questionId);
        if (!belongs) return null;

        var answer = await _quizRepo.GetAnswerAsync(answerId);
        return answer?.IsCorrect;
    }
}
