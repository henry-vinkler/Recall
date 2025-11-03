namespace RecallApi.Dtos;

public class CheckAnswerResponse
{
    public bool Correct { get; set; }
    public CheckAnswerResponse() { }
    public CheckAnswerResponse(bool correct) => Correct = correct;
}