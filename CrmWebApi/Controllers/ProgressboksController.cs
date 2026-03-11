using System;
using Domain.Entities;
using Infrastructure.Interfaces;
using Infrastructure.Services;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace CrmWebApi.Controllers;
[ApiController]
[Route("api")]
public class ProgressboksController:ControllerBase
{
  private readonly IProgressBookService progressBookService = new ProgressBookService();
  [HttpPost("progress")]
  public async Task<ActionResult<string>> AddProgressAsync(ProgressBook progress)
    {
        var res=await progressBookService.AddProgressAsync(progress);
        return Ok(res);
    }
    [HttpPut("progress/{id:int}")]
    public async Task<ActionResult<string>> UpdateProgressAsync(int id, ProgressBook progress)
    {
        var res = await progressBookService.UpdateProgressAsync(id, progress);
        
        if (res.Contains("Error") || res.Contains("Failed"))
        {
            return BadRequest(res); 
        }
        
        return Ok(res);
    }
    [HttpGet("students/{id:int}/progress")]
    public async Task<ActionResult<List<ProgressBook>>> GetProgressByStudentIdAsync(int id)
    {
        var res = await progressBookService.GetProgressByStudentIdAsync(id);
        
        if (res == null || res.Count == 0)
        {
            return NotFound($"No progress records found for student with id: {id}");
        }
        
        return Ok(res);
    }
    [HttpGet("groups/{groupId}/progress")]
    public async Task<ActionResult<List<ProgressBook>>> GetProgressByGroupIdAsync(int groupId)
    {
        var res = await progressBookService.GetProgressByGroupIdAsync(groupId);
        return Ok(res);
    }
}
