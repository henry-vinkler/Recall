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

    public QuestionnairesController(DataContext ctx) => _ctx = ctx;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Questionnaire>>> GetAll()
    {
        var items = await _ctx.Questionnaires
            .OrderBy(q => q.Id)
            .ToListAsync();

        return Ok(items);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Questionnaire>> GetById(int id)
    {
        var item = await _ctx.Questionnaires.FindAsync(id);
        if (item == null) return NotFound();
        return Ok(item);
    }
}
