namespace RecallApi.Models.Dto;

public record QuestionnaireDto(int Id, string Title, List<QuestionDto> Questions);
public record QuestionDto(int Id, string Text, List<AnswerDto> Options);
public record AnswerDto(int Id, string Label, string Text);

public record CheckAnswerRequest(int QuestionId, int AnswerId);
public record CheckAnswerResponse(bool Correct);