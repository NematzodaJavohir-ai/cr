using Domain.Entities;
using Infrastructure.Interfaces;
using Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;
using Group = Domain.Entities.Group;

namespace CrmWebApi.Controllers;

[ApiController]
[Route("api")]
public class GroupsController : ControllerBase
{
    private readonly IGroupService _groupService = new GroupService();

    [HttpPost("groups")]
    public async Task<ActionResult<string>> CreateGroupAsync(Group group)
    {
        var res = await _groupService.CreateGroupAsync(group);
        return Ok(res);
    }

    [HttpGet("groups")]
    public async Task<ActionResult<List<Group>>> GetGroupsAsync()
    {
        var res = await _groupService.GetGroupsAsync();
        return Ok(res);
    }

    [HttpGet("groups/{id:int}")]
    public async Task<ActionResult<Group?>> GetGroupByIdAsync(int id)
    {
        var res = await _groupService.GetGroupByIdAsync(id);
        if (res == null)
        {
            return NotFound($"Group with id {id} not found.");
        }
        return Ok(res);
    }

    [HttpPut("groups/{id:int}")]
    public async Task<ActionResult<string>> UpdateGroupAsync(int id, Group group)
    {
        var res = await _groupService.UpdateGroupAsync(id, group);
        return Ok(res);
    }

    [HttpDelete("groups/{id:int}")]
    public async Task<ActionResult<string>> DeleteGroupAsync(int id)
    {
        var res = await _groupService.DeleteGroupAsync(id);
        return Ok(res);
    }
    [HttpGet("{groupId}/top-students")]
public async Task<IActionResult> GetTopStudents(int groupId) 
{
    var res = await _groupService.GetTopStudentsByGroupAsync(groupId);
    return Ok(res);
}
}
