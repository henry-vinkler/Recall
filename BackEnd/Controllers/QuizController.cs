using Microsoft.AspNetCore.Mvc;
using RecallApi.Data.Repos;
using RecallApi.Dtos;
using RecallApi.Models;
using RecallApi.Services;
using RecallApi.Utils;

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
        try
        {
            if (quiz == null)
            {
                return BadRequest("Quiz data is required");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existingQuiz = await _quizRepo.GetByQuizSourceIdAsync(quiz.QuizSourceId);

            if (existingQuiz != null)
            {
                var savedQuiz = await _quizRepo.UpdateAsync(quiz, existingQuiz.Id);
                return Ok(savedQuiz);
            }
            else
            {
                var savedQuiz = await _quizRepo.CreateAsync(quiz);
                return Ok(savedQuiz);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error saving quiz: {ex.Message}");
            Console.WriteLine($"Stack trace: {ex.StackTrace}");
            Console.WriteLine($"Inner exception: {ex.InnerException?.Message}");
            return StatusCode(500, new { error = ex.Message, innerError = ex.InnerException?.Message, stackTrace = ex.StackTrace });
        }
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