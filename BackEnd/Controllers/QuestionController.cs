using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OpenAI.Chat;

namespace RecallApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class QuestionController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok("Hello from QuestionController");
    }
}
