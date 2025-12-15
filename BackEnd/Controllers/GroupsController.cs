using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RecallApi.Data.Repos;
using RecallApi.Dtos;
using RecallApi.Mappers;
using RecallApi.Utils;

namespace RecallApi.Controllers;

[Authorize]
[ApiController]
[Route("api/groups")]
public class GroupsController(GroupRepo groupRepo) : ControllerBase
{
    private readonly GroupRepo _groupRepo = groupRepo;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<GroupDto>>> GetAll()
    {
        var groups = await _groupRepo.GetAllAsync();
        return Ok(groups.Select(g => g.ToGroupDto()));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<GroupDto>> GetById(Guid id)
    {
        var group = await _groupRepo.GetByIdAsync(id);
        return group is null ? NotFound() : Ok(group.ToGroupDto());
    }

    [HttpPost]
    public async Task<ActionResult<GroupDto>> Create([FromBody] CreateGroupRequest request)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var ownerId = User.GetCurrentUserId();
        var group = await _groupRepo.CreateAsync(request, ownerId);
        return CreatedAtAction(nameof(GetById), new { id = group.Id }, group.ToGroupDto());
    }

    [HttpPost("{groupId:guid}/users")]
    public async Task<ActionResult<GroupDto>> AddUser(Guid groupId, [FromBody] AddUserToGroupRequest request)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        try
        {
            var group = await _groupRepo.AddUserAsync(groupId, request.UserId);
            return Ok(group.ToGroupDto());
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{groupId:guid}/users/{userId:guid}")]
    public async Task<ActionResult<GroupDto>> RemoveUser(Guid groupId, Guid userId)
    {
        try
        {
            var group = await _groupRepo.RemoveUserAsync(groupId, userId);
            return Ok(group.ToGroupDto());
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{groupId:guid}")]
    public async Task<IActionResult> Delete(Guid groupId)
    {
        var deleted = await _groupRepo.DeleteAsync(groupId);
        return deleted ? NoContent() : NotFound();
    }
}
