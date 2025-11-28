namespace RecallApi.Dtos;

public class QuestionAttemptDto
{
    public Guid Id { get; set; }
    public string Text { get; set; } = "";
    public int OrderNo { get; set; }
    public List<AnswerAttemptDto> Options { get; set; } = [];
}
