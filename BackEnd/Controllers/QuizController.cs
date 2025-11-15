using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RecallApi.Data.Repos;
using RecallApi.Dtos;
using RecallApi.Models.Classes;
using RecallApi.Services;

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
    public async Task<ActionResult<Quiz>> GenerateQuiz([FromBody] GenerateQuizRequest request)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var quizSource = await _quizSourceRepo.GetByIdAsync(request.QuizSourceId);
        if (quizSource == null) return NotFound($"Quiz source with ID {request.QuizSourceId} not found.");

        var generatedQuiz = await _generator.GenerateQuiz(quizSource, request);

        if (string.IsNullOrWhiteSpace(generatedQuiz.Category))
            generatedQuiz.Category = quizSource.Category ?? string.Empty;

        var questions = QuizRepo.CreateQuestionsFromData(generatedQuiz.Questions, generatedQuiz.Id, isNew: true);

        generatedQuiz.Questions = questions;

        return CreatedAtAction(nameof(GetQuizById), new { id = generatedQuiz.Id }, generatedQuiz);
    }

    [HttpPut("update")]
    public async Task<IActionResult> UpdateQuiz([FromBody] Quiz quiz)
    {
        if (quiz == null) return BadRequest("Quiz data is required");
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var exists = await _quizRepo.ExistsAsync(quiz.Id);

        if (!exists)
        {
            var createdQuiz = await _quizRepo.CreateQuizAsync(quiz);
            return CreatedAtAction(nameof(GetQuizById), new { id = createdQuiz.Id }, createdQuiz);
        }
        else
        {
            var savedQuiz = await _quizRepo.UpdateQuizAsync(quiz);
            return Ok(savedQuiz);
        }
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Quiz>>> GetAllQuizzes([FromQuery] Guid? quizSourceId)
    {
        var quizzes = await _quizRepo.GetAllAsync(quizSourceId);
        return Ok(quizzes);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Quiz>> GetQuizById([FromRoute] Guid id)
    {
        var quiz = await _quizRepo.GetByIdAsync(id);
        return quiz == null ? NotFound() : Ok(quiz);
    }

    [HttpGet("{id:guid}/take")]
    public async Task<ActionResult<QuizDto>> Take(Guid id)
    {
        var dto = await _quizRepo.GetStudentQuizDtoByIdAsync(id);
        return dto is null ? NotFound() : Ok(dto);
    }

    [HttpPost("{quizId:guid}/check-answer")]
    public async Task<ActionResult<CheckAnswerResponse>> Check([FromRoute] Guid quizId, [FromBody] CheckAnswerRequest body)
    {
        var correct = await _quizRepo.IsAnswerCorrectAsync(body.QuestionId, body.AnswerId);
        if (correct is null) return NotFound();
        return Ok(new CheckAnswerResponse(correct.Value));
    }
}