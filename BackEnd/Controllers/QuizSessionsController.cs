using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RecallApi.Data.Repos;
using RecallApi.Mappers;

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
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                          ?? User.FindFirst("sub")?.Value;

        if (userIdClaim is null || !Guid.TryParse(userIdClaim, out var userId))
            return Unauthorized();

        var session = await _sessionRepo.StartAsync(body.QuizId, userId);
        if (session == null)
            return NotFound();

        return Ok(session.ToStartResponse());
    }
}
