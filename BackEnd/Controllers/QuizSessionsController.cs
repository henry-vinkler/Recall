<<<<<<< HEAD
<<<<<<< HEAD
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RecallApi.Data.Repos;
using RecallApi.Mappers;
using RecallApi.Utils;

namespace RecallApi.Controllers;

[Authorize]
=======
=======
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
>>>>>>> ec608eb (fix: now the issue-related code works with the auth system + useless seeded user-related data from older commits removed from DataContext + fetching moved to quizSessionsStore)
using Microsoft.AspNetCore.Mvc;
using RecallApi.Data.Repos;
using RecallApi.Mappers;

namespace RecallApi.Controllers;

<<<<<<< HEAD
>>>>>>> 570a022 (WIP: feat: backend part done)
=======
[Authorize]
>>>>>>> ec608eb (fix: now the issue-related code works with the auth system + useless seeded user-related data from older commits removed from DataContext + fetching moved to quizSessionsStore)
[ApiController]
[Route("api/quiz-sessions")]
public class QuizSessionsController(QuizSessionRepo sessionRepo) : ControllerBase
{
    private readonly QuizSessionRepo _sessionRepo = sessionRepo;

    [HttpPost("start")]
    public async Task<ActionResult<StartQuizSessionResponse>> Start([FromBody] StartQuizSessionRequest body)
    {
<<<<<<< HEAD
<<<<<<< HEAD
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
=======
        var session = await _sessionRepo.StartAsync(body.QuizId, body.UserId);
=======
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                          ?? User.FindFirst("sub")?.Value;

        if (userIdClaim is null || !Guid.TryParse(userIdClaim, out var userId))
            return Unauthorized();

        var session = await _sessionRepo.StartAsync(body.QuizId, userId);
>>>>>>> ec608eb (fix: now the issue-related code works with the auth system + useless seeded user-related data from older commits removed from DataContext + fetching moved to quizSessionsStore)
        if (session == null)
            return NotFound();

<<<<<<< HEAD
        return Ok(new StartQuizSessionResponse
        {
            SessionId = session.Id,
            CreatedAt = session.CreatedAt
        });
>>>>>>> 570a022 (WIP: feat: backend part done)
=======
        return Ok(session.ToStartResponse());
>>>>>>> 82d6e13 (fix: fixes from merge request comments applied for backend.)
    }
}
