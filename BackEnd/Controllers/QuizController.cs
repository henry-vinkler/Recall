using Microsoft.AspNetCore.Mvc;
using RecallApi.Data.Repos;
using RecallApi.Dtos;
using RecallApi.Models;
using RecallApi.Services;

namespace RecallApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class QuizController(
    QuizGenerator generator,
    QuizRepo quizRepo,
    QuizSourceRepo quizSourceRepo) : ControllerBase // Inject QuizSourceRepo
{
    private readonly QuizGenerator _generator = generator;
    private readonly QuizRepo _quizRepo = quizRepo;
    private readonly QuizSourceRepo _quizSourceRepo = quizSourceRepo;

    [HttpGet("by-source/{quizSourceId}")]
    public async Task<ActionResult<Quiz>> GetByQuizSourceId(Guid quizSourceId)
    {
        var quiz = await _quizRepo.GetByQuizSourceIdAsync(quizSourceId);
        if (quiz == null)
        {
            return NotFound($"No quiz found for QuizSourceId {quizSourceId}");
        }
        return Ok(quiz);
    }

    [HttpPost("generate")]
    public async Task<ActionResult<Quiz>> Generate([FromBody] GenerateQuizRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var quizSource = await _quizSourceRepo.GetByIdAsync(request.QuizSourceId);
        if (quizSource == null)
        {
            return NotFound($"Quiz source with ID {request.QuizSourceId} not found.");
        }

        var generatedQuiz = await _generator.GenerateQuiz(quizSource, request.QuestionCount);

        return Ok(generatedQuiz);
    }

    [HttpPost("save")]
    public async Task<IActionResult> SaveQuiz([FromBody] Quiz quiz)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        quiz.CreatedAt = DateTime.UtcNow;
        quiz.UpdatedAt = null;

        var savedQuiz = await _quizRepo.CreateAsync(quiz);
        return CreatedAtAction(nameof(GetQuizById), new { id = savedQuiz.Id }, savedQuiz);
    }

    [HttpGet("{id:guid}", Name = "GetQuizById")]
    public async Task<ActionResult<Quiz>> GetQuizById(Guid id)
    {
        var quiz = await _quizRepo.GetByIdAsync(id);
        if (quiz == null)
        {
            return NotFound();
        }
        return Ok(quiz);
    }
}