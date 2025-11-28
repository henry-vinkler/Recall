namespace RecallApi.Dtos;

public class CheckAnswerRequest
{
    public Guid QuestionId { get; set; }
    public Guid AnswerId { get; set; }
}
