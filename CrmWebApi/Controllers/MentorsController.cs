using Domain.Entities;
using Infrastructure.Interfaces;
using Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace CrmWebApi.Controllers;

[ApiController]
[Route("api")]
public class MentorsController : ControllerBase
{
    private readonly IMentorService mentorService = new MentorService();

    [HttpPost("mentors")]
    public async Task<ActionResult<string>> CreateMentorAsync(Mentor mentor)
    {
        var res = await mentorService.CreateMentorAsync(mentor);
        return Ok(res);
    }

    [HttpGet("mentors")]
    public async Task<ActionResult<List<Mentor>>> GetMentorsAsync()
    {
        var res = await mentorService.GetMentorsAsync();
        return Ok(res);
    }

    [HttpGet("mentors/{id:int}")]
    public async Task<ActionResult<Mentor?>> GetMentorByIdAsync(int id)
    {
        var res = await mentorService.GetMentorByIdAsync(id);
        if (res == null) return NotFound($"Mentor with id {id} not found.");
        return Ok(res);
    }

    [HttpPut("mentors/{id:int}")]
    public async Task<ActionResult<string>> UpdateMentorAsync(int id, Mentor mentor)
    {
        var res = await mentorService.UpdateMentorAsync(id, mentor);
        return Ok(res);
    }

    [HttpDelete("mentors/{id:int}")]
    public async Task<ActionResult<string>> DeleteMentorAsync(int id)
    {
        var res = await mentorService.DeleteMentorAsync(id);
        return Ok(res);
    }
}
