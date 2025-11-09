using Microsoft.AspNetCore.Mvc;
using RecallApi.Data.Repos;
using RecallApi.Dtos;

namespace RecallApi.Controllers;

[ApiController]
[Route("api/quiz-sessions")]
public class QuizSessionsController(QuizSessionRepo sessionRepo) : ControllerBase
{
    private readonly QuizSessionRepo _sessionRepo = sessionRepo;

    [HttpPost("start")]
    public async Task<ActionResult<StartQuizSessionResponse>> Start([FromBody] StartQuizSessionRequest body)
    {
        var session = await _sessionRepo.StartAsync(body.QuizId, body.UserId);
        if (session == null)
            return NotFound();

        return Ok(new StartQuizSessionResponse
        {
            SessionId = session.Id,
            CreatedAt = session.CreatedAt
        });
    }
}
