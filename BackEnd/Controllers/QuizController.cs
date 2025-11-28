using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RecallApi.Data.Repos;
using RecallApi.Dtos;
using RecallApi.Mappers;
using RecallApi.Models.Classes;
using RecallApi.Services.QuizGeneration;
using RecallApi.Utils;

namespace RecallApi.Controllers;

[Authorize]
[ApiController]
[Route("api/quiz")]
public class QuizController(
    QuizGenerator generator,
    QuizRepo quizRepo,
    QuizSourceRepo quizSourceRepo) : ControllerBase
{
    private readonly QuizGenerator _generator = generator;
    private readonly QuizRepo _quizRepo = quizRepo;
    private readonly QuizSourceRepo _quizSourceRepo = quizSourceRepo;

    [HttpPost("generate")]
    public async Task<ActionResult<QuizDto>> GenerateQuiz([FromBody] GenerateQuizRequest request)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        try
        {
            var userId = User.GetCurrentUserId();

            var quizSource = await _quizSourceRepo.GetByIdAsync(request.QuizSourceId);
            if (quizSource == null) return NotFound($"Quiz source with ID {request.QuizSourceId} not found.");

            var generatedQuiz = await _generator.GenerateQuiz(quizSource, request);
            generatedQuiz.UserId = userId;

            if (string.IsNullOrWhiteSpace(generatedQuiz.Category))
                generatedQuiz.Category = quizSource.Category ?? string.Empty;

            var questions = QuizRepo.CreateQuestionsFromData(generatedQuiz.Questions, generatedQuiz.Id);

            generatedQuiz.Questions = questions; ;
            generatedQuiz.Variant = await _quizRepo.GetVariantAsync(quizSource.Id) + 1;

            return CreatedAtAction(nameof(GetQuizById), new { id = generatedQuiz.Id }, generatedQuiz.ToQuizDto());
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

    [HttpPost("save")]
    public async Task<ActionResult<QuizDto>> SaveQuiz([FromBody] Quiz quiz)
    {
        if (quiz == null) return BadRequest("Quiz data is required");
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var createdQuiz = await _quizRepo.CreateQuizAsync(quiz);
        return Ok(createdQuiz);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Quiz>>> GetAllQuizzes([FromQuery] Guid? quizSourceId)
    {
        var quizzes = await _quizRepo.GetAllAsync(quizSourceId);
        return Ok(quizzes);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<QuizDto>> GetQuizById([FromRoute] Guid id)
    {
        var quiz = await _quizRepo.GetByIdAsync(id);
        return quiz == null ? NotFound() : Ok(quiz.ToQuizDto());
    }

    [HttpGet("{id:guid}/take")]
    public async Task<ActionResult<QuizAttemptDto>> Take(Guid id)
    {
        var dto = await _quizRepo.TakeQuizAsync(id);
        return dto is null ? NotFound() : Ok(dto);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteQuiz([FromRoute] Guid id)
    {
        var userId = User.TryGetCurrentUserId();
        if (userId == null) return Forbid();

        var quiz = await _quizRepo.GetByIdAsync(id);

        if (quiz == null) return NotFound();
        if (quiz.UserId != userId) return Forbid();

        var deleted = await _quizRepo.SoftDeleteAsync(id);
        return deleted ? NoContent() : NotFound();
    }
}
