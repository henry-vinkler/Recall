using Microsoft.AspNetCore.Mvc;
using RecallApi.Data.Repos;
using RecallApi.Dtos;
using RecallApi.Models.Classes;
using RecallApi.Services;

namespace RecallApi.Controllers;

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
    public async Task<ActionResult<Quiz>> GenerateQuiz([FromBody] GenerateQuizRequest request)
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
        if (quiz == null) return BadRequest("Quiz data is required");

        if (!ModelState.IsValid) return BadRequest(ModelState);

        var existingQuiz = await _quizRepo.GetByQuizSourceIdAsync(quiz.QuizSourceId);

        if (existingQuiz != null)
        {
            var updatedQuiz = await _quizRepo.UpdateWithNewQuestionsAsync(existingQuiz.Id, quiz);
            return Ok(updatedQuiz);
        }
        else
        {
            var createdQuiz = await _quizRepo.CreateAsync(quiz);
            return Ok(createdQuiz);
        }
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Quiz>>> GetAllQuizzes()
    {
        var quizzes = await _quizRepo.GetAllAsync();
        return Ok(quizzes);
    }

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

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Quiz>> GetQuizById([FromRoute] Guid id)
    {
        var quiz = await _quizRepo.GetByIdAsync(id);
        return quiz == null ? NotFound() : Ok(quiz);
    }
}