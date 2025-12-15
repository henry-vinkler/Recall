using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RecallApi.Data.Repos;
using RecallApi.Dtos;
using RecallApi.Mappers;
using RecallApi.Models.Classes;
using RecallApi.Utils;

namespace RecallApi.Controllers;

[Authorize]
[ApiController]
[Route("api/quizsource")]
public class QuizSourceController(QuizSourceRepo quizSourceRepo) : ControllerBase
{
    private readonly QuizSourceRepo _quizSourceRepo = quizSourceRepo;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<QuizSource>>> GetAll()
    {
        var userId = User.TryGetCurrentUserId();
        if (userId == null) return Forbid();

        var quizSources = await _quizSourceRepo.GetAllAsync(userId.Value);
        return Ok(quizSources);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<QuizSourceDto>> GetById(Guid id)
    {
        var userId = User.TryGetCurrentUserId();
        if (userId == null) return Forbid();

        var quizSource = await _quizSourceRepo.GetByIdAsync(id);

        if (quizSource == null)
        {
            return NotFound($"Quiz source with ID {id} not found.");
        }

        return Ok(quizSource);
    }

    [HttpGet("categories")]
    public async Task<ActionResult<IEnumerable<string>>> GetCategories()
    {
        var categories = await _quizSourceRepo.GetCategories();
        return Ok(categories);
    }

    [HttpPost]
    public async Task<ActionResult<QuizSourceDto>> Create([FromBody] QuizSource quizSource)
    {
        var userId = User.TryGetCurrentUserId();
        if (userId == null) return Forbid();

        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        quizSource.UserId = userId.Value;
        quizSource.CreatedAt = DateTime.UtcNow;

        var createdQuizSource = await _quizSourceRepo.CreateAsync(quizSource);

        return CreatedAtAction(
          nameof(GetById),
          new { id = createdQuizSource.Id },
          createdQuizSource.ToQuizSourceDto()
        );
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<QuizSourceDto>> Update(Guid id, [FromBody] UpdateQuizSourceRequest updateRequest)
    {
        var userId = User.TryGetCurrentUserId();
        var quizSource = await _quizSourceRepo.GetByIdAsync(id);

        if (userId == null || userId != quizSource?.UserId) return Forbid();

        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var updatedQuizSource = await _quizSourceRepo.UpdateAsync(id, updateRequest);

        if (updatedQuizSource == null)
        {
            return NotFound($"Quiz source with ID {id} not found or update failed.");
        }

        return Ok(updatedQuizSource.ToQuizSourceDto());
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var success = await _quizSourceRepo.DeleteAsync(id);

        if (!success)
        {
            return NotFound($"Quiz source with ID {id} not found.");
        }

        return NoContent();
    }

    [HttpHead("{id}")]
    public async Task<IActionResult> Exists(Guid id)
    {
        var exists = await _quizSourceRepo.ExistsAsync(id);

        if (!exists)
        {
            return NotFound();
        }

        return Ok();
    }
}
