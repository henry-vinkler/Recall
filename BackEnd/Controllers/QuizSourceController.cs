using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RecallApi.Data.Repos;
using RecallApi.Dtos;
using RecallApi.Models.Classes;

namespace RecallApi.Controllers;

[Authorize]
[ApiController]
[Route("api/quizsource")]
public class QuizSourceController(QuizSourceRepo quizSourceRepo) : ControllerBase
{
    private readonly QuizSourceRepo _quizSourceRepo = quizSourceRepo;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<QuizSourceDocument>>> GetAll()
    {
        var quizSources = await _quizSourceRepo.GetAllAsync();
        return Ok(quizSources);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<QuizSourceDocument>> GetById(Guid id)
    {
        var quizSource = await _quizSourceRepo.GetByIdAsync(id);

        if (quizSource == null)
        {
            return NotFound($"Quiz source with ID {id} not found.");
        }

        return Ok(quizSource);
    }
    [HttpGet("categories")]
    public async Task<ActionResult<QuizSourceDocument>> GetCategories()
    {
        var categories = await _quizSourceRepo.GetCategories();
        return Ok(categories);
    }

    [HttpPost]
    public async Task<ActionResult<QuizSourceDocument>> Create([FromBody] QuizSourceDocument quizSource)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        quizSource.CreatedAt = DateTime.UtcNow;
        quizSource.UpdatedAt = null;

        var createdQuizSource = await _quizSourceRepo.CreateAsync(quizSource);

        return CreatedAtAction(
          nameof(GetById),
          new { id = createdQuizSource.Id },
          createdQuizSource
        );
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<QuizSourceDocument>> Update(Guid id, [FromBody] UpdateQuizSourceRequest updateRequest)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var updatedQuizSource = await _quizSourceRepo.UpdateAsync(id, updateRequest);

        if (updatedQuizSource == null)
        {
            return NotFound($"Quiz source with ID {id} not found or update failed.");
        }

        return Ok(updatedQuizSource);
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
