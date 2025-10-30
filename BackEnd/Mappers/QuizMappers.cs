using RecallApi.Dtos;
using RecallApi.Models.Classes;

namespace RecallApi.Mappers;

public static class QuizMappers
{
    public static QuizDto ToQuizDto(this Quiz quiz)
    {
        var dto = new QuizDto
        {
            Id = quiz.Id,
            Title = quiz.Title,
            Questions = []
        };

        var labels = new[] { "A", "B", "C", "D" };

        foreach (var q in quiz.Questions)
        {
            var qDto = new QuestionDto
            {
                Id = q.Id,
                Text = q.Text,
                Options = []
            };

            int i = 0;
            foreach (var a in q.Answers)
            {
                if (i >= labels.Length) break;
                qDto.Options.Add(new AnswerDto
                {
                    Id = a.Id,
                    Label = labels[i],
                    Text = a.Text
                });
                i++;
            }

            dto.Questions.Add(qDto);
        }

        return dto;
    }
}