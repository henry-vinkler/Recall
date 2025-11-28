namespace RecallApi.Dtos;

public class QuestionDto
{
    public Guid Id { get; set; }
    public Guid QuizId { get; set; }
    public string Text { get; set; } = "";
    public string Explanation { get; set; } = "";
    public int OrderNo { get; set; }
    public List<AnswerDto> Answers { get; set; } = [];
}
