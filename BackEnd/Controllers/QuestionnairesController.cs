using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecallApi.Data;
using RecallApi.Models;

namespace RecallApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class QuestionnairesController : ControllerBase
{
    private readonly DataContext _ctx;

    private const int QuizSourceOffset = 1_000_000;

    public QuestionnairesController(DataContext ctx) => _ctx = ctx;

    private static int ToClientId(Guid guid)
    {
        var b = guid.ToByteArray();
        var val = BitConverter.ToInt32(b, 0);
        if (val == int.MinValue) val = int.MaxValue; 
        return QuizSourceOffset + Math.Abs(val);
    }

    private static Questionnaire MapFromQuizSource(QuizSourceDocument s) => new Questionnaire
    {
        Id = ToClientId(s.Id),
        Title = s.Title,
        Description = s.Description ?? string.Empty,
    };

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Questionnaire>>> GetAll()
    {
        var dbQs = await _ctx.Questionnaires
            .AsNoTracking()
            .OrderBy(q => q.Id)
            .ToListAsync();

        var projected = await _ctx.QuizSource
            .AsNoTracking()
            .Where(s => s.IsActive)
            .OrderByDescending(s => s.CreatedAt)
            .Select(s => MapFromQuizSource(s))
            .ToListAsync();

        var all = dbQs.Concat(projected).ToList();

        return Ok(all);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Questionnaire>> GetById(int id)
    {
        if (id < QuizSourceOffset)
        {
            var item = await _ctx.Questionnaires.FindAsync(id);
            if (item == null) return NotFound();
            return Ok(item);
        }

        var srcList = await _ctx.QuizSource
            .AsNoTracking()
            .Where(s => s.IsActive)
            .ToListAsync();

        var src = srcList.FirstOrDefault(s => ToClientId(s.Id) == id);
        if (src == null) return NotFound();

        return Ok(MapFromQuizSource(src));
    }
}
