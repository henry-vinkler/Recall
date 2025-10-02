namespace RecallApi.Models;

public class Question
{
    public int Id { get; set; }
    public string Text { get; set; }

    public ICollection<Answer> Answers { get; set; }

    public int QuestionnaireId { get; set; }
    public Questionnaire Questionnaire { get; set; }
}