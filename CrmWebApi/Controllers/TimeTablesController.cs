using Domain.Entities;
using Infrastructure.Interfaces;
using Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace CrmWebApi.Controllers;

[ApiController]
[Route("api")]
public class TimeTablesController : ControllerBase
{
    private readonly ITimeTableService _timeTableService = new TimeTableService();

    [HttpGet("groups/{groupId:int}/timetable")]
    public async Task<ActionResult<List<TimeTable>>> GetTimeTableByGroupId(int groupId)
    {
        var res = await _timeTableService.GetTimeTableByGroupIdAsync(groupId);
        if (res == null || res.Count == 0)
        {
            return NotFound($"No timetable found for group with id: {groupId}");
        }
        return Ok(res);
    }

    [HttpPost("timetable")]
    public async Task<ActionResult<string>> CreateTimeTable(TimeTable timeTable)
    {
        var res = await _timeTableService.CreateTimeTableAsync(timeTable);
        if (res.Contains("Error") || res.Contains("Failed"))
        {
            return BadRequest(res);
        }
        return Ok(res);
    }

    [HttpPut("timetable/{id:int}")]
    public async Task<ActionResult<string>> UpdateTimeTable(int id, TimeTable timeTable)
    {
        var res = await _timeTableService.UpdateTimeTableAsync(id, timeTable);
        if (res.Contains("Error") || res.Contains("Failed"))
        {
            return BadRequest(res);
        }
        return Ok(res);
    }

    [HttpDelete("timetable/{id:int}")]
    public async Task<ActionResult<string>> DeleteTimeTable(int id)
    {
        var res = await _timeTableService.DeleteTimeTableAsync(id);
        if (res.Contains("Error") || res.Contains("Failed"))
        {
            return BadRequest(res);
        }
        return Ok(res);
    }

    [HttpGet("timetable/{id:int}")]
    public async Task<ActionResult<TimeTable>> GetTimeTableById(int id)
    {
        var res = await _timeTableService.GetTimeTableByIdAsync(id);
        if (res == null) return NotFound();
        return Ok(res);
    }
}
