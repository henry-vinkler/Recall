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
        try
        {
            var userId = User.GetCurrentUserId();

            var session = await _sessionRepo.StartAsync(body.QuizId, userId);
            if (session == null)
                return NotFound();

            return Ok(session.ToStartResponse());
        }
        catch (UnauthorizedAccessException ex)
        {
            return Forbid(ex.Message);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
