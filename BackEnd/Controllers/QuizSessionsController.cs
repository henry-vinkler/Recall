using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RecallApi.Data.Repos;
using RecallApi.Dtos;
using RecallApi.Mappers;
using RecallApi.Utils;

namespace RecallApi.Controllers;

[Authorize]
[ApiController]
[Route("api/quiz-sessions")]
public class QuizSessionsController(QuizSessionRepo sessionRepo) : ControllerBase
{
    private readonly QuizSessionRepo _sessionRepo = sessionRepo;

    [HttpPost("start")]
    public async Task<ActionResult<StartQuizSessionResponse>> Start([FromBody] StartQuizSessionRequest body)
    {
        var userId = User.TryGetCurrentUserId();
        if (userId == null) return Forbid();

        var session = await _sessionRepo.StartAsync(body.QuizId, userId.Value);
        if (session == null) return NotFound();

        return Ok(session.ToStartResponse());
    }

    [HttpPost("{quizSessionId:guid}/check-answer")]
    public async Task<ActionResult<CheckAnswerResponse>> CheckAnswer(
        [FromRoute] Guid quizSessionId,
        [FromBody] CheckAnswerRequest body)
    {
        var userId = User.TryGetCurrentUserId();
        if (userId == null) return Forbid();

        var attempt = await _sessionRepo.RecordAnswerAttemptAsync(
            quizSessionId,
            body.QuestionId,
            body.AnswerId,
            userId.Value);

        if (attempt is null) return NotFound();

        var isCorrect = attempt.IsCorrect == true;
        return Ok(new CheckAnswerResponse(isCorrect));
    }

    [HttpGet("{quizSessionId:guid}/summary")]
    public async Task<ActionResult<QuizSessionSummaryResponse>> GetSummary([FromRoute] Guid quizSessionId)
    {
        var userId = User.TryGetCurrentUserId();
        if (userId == null) return Forbid();

        var session = await _sessionRepo.GetWithDetailsAsync(quizSessionId, userId.Value);
        if (session is null) return NotFound();

        return Ok(session.ToSummaryDto());
    }
}
