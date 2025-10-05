using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OpenAI.Chat;
using RecallApi.Dtos;
using RecallApi.Models;
using RecallApi.Services;
using System.Reflection.Emit;

namespace RecallApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class QuestionnaireController : ControllerBase
{
    private readonly QuestionnaireGenerator _generator;

    public QuestionnaireController(QuestionnaireGenerator generator)
    {
        _generator = generator;
    }

    [HttpGet("generate")]
    public async Task<IActionResult> Generate([FromQuery] string title = "European Capitals")
    {
        string material = "The capital of France is Paris. The capital of Germany is Berlin. The capital of Italy is Rome. The capital of Spain is Madrid. The capital of Portugal is Lisbon. The capital of Netherlands is Amsterdam. The capital of Belgium is Brussels. The capital of Switzerland is Bern. The capital of Austria is Vienna. The capital of Poland is Warsaw.";

        Questionnaire questionnaire = await _generator.GenerateQuestionnaire(material, title, 3);

        return Ok(questionnaire);
    }

    [HttpPost("generate_from")]
    public async Task<IActionResult> GenerateFrom([FromBody] GenerateRequestModel request)
    {
        if (string.IsNullOrWhiteSpace(request.Material))
        {
            return BadRequest("Material cannot be empty.");
        }
        Questionnaire questionnaire = await _generator.GenerateQuestionnaire(
            request.Material,
            request.Title,
            request.QuestionCnt
        );

        return Ok(questionnaire);
    }
}