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

    [HttpGet("student/by-source/{quizSourceId:guid}")]
    public async Task<ActionResult<QuizDto>> GetStudentQuizBySource(
        Guid quizSourceId,
        [FromServices] StudentQuizService student)
    {
        var dto = await student.BuildStudentQuizDtoAsync(quizSourceId);
        if (dto is null)
            return NotFound($"No quiz found for quiz source ID {quizSourceId}");

        return Ok(dto);
    }

    [HttpPost("student/check")]
    public async Task<ActionResult<CheckAnswerResponse>> CheckStudentAnswer(
        [FromBody] CheckAnswerRequest body,
        [FromServices] StudentQuizService student)
    {
        if (body is null) return BadRequest();

        var correct = await student.CheckAnswerAsync(body.QuestionId, body.AnswerId);
        if (correct is null) return NotFound();

        return Ok(new CheckAnswerResponse(correct.Value));
    }
}