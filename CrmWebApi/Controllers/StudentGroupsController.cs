using System;
using Domain.Entities;
using Infrastructure.Interfaces;
using Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace CrmWebApi.Controllers;
[ApiController]
[Route("api")]
public class StudentGroupsController:ControllerBase
{
  private readonly IStudentGroupService studentGroupService=new StudentGroupService();

[HttpPost("groups/{groupId:int}/students/{studentId:int}")]
  public async Task<string> AddStudentToGroupAsync(int groupId,int studentId)
    {
        var studentGroup = new StudentGroup()
        {
         GroupId=groupId,
         StudentId=studentId,
         JoinedDate=DateTime.UtcNow
        };
        var res = await studentGroupService.AddStudentToGroupAsync(studentGroup);
        return res;
    }
    [HttpDelete("groups/{groupId:int}/students/{studentId:int}")]
    public async Task<ActionResult<string>> DeleteStudentFromGroup(int groupId, int studentId)
    {
        var result = await studentGroupService.DeleteStudentFromGroupAsync(groupId,studentId); 
        return Ok(result);
    }
    [HttpGet("studentgroups")]
    public async Task<ActionResult<List<StudentGroup>>> GetAllStudentGroups()
    {
        return Ok(await studentGroupService.GetStudentGroupsAsync());
    }
    [HttpGet("groups/{groupId:int}/students")]
    public async Task<ActionResult<List<StudentGroup>>> GetStudentsByGroupIdAsync(int groupId)
    {
        var students = await studentGroupService.GetStudentsByGroupIdAsync(groupId);
        if (students == null || students.Count == 0) 
            return NotFound("No students found in this group.");
            
        return Ok(students);
    }
}
