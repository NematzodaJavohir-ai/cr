using System;
using Domain.Entities;
using Infrastructure.Interfaces;
using Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace CrmWebApi.Controllers;
[ApiController]
[Route("api")]
public class StudentsController:ControllerBase
{
 private readonly IStudentService studentService = new StudentService();
    [HttpPost("student")]
   public async Task<ActionResult<string>>CreateStudentAsync(Student student)
    {
         var res= await studentService.CreateStudentAsync(student);
         return Ok(res);
    }
     [HttpGet("student")]
  public async Task<ActionResult<List<Student>>> GetStudentsAsync()
    {
        var res =await  studentService.GetStudentsAsync();
        return Ok(res);
    }
    [HttpGet("students/{id:int}")]
  public async Task<ActionResult<Student?>>GetStudentByIdAsync(int id)
    {
        var res = await studentService.GetStudentByIdAsync(id);
        if(res == null)
        {
            return NotFound($"No students found  with this id:{id}");
        }
        return Ok(res);
    }
    [HttpPut("students/{id:int}")]
  public async Task<ActionResult<string>>UpdateStudentAsync(int id,Student student)
    {
        var res= await studentService.UpdateStudentAsync(id,student);
         return Ok(res);
    }
    [HttpDelete("students/{id:int}")]
  public async Task<ActionResult<string>> DeleteStudentAsync(int id)
    {
        var res =await studentService.DeleteStudentAsync(id);
        return Ok(res);
    }
    [HttpGet("{id}/average-grade")]
public async Task<IActionResult> GetAverageGrade(int id) 
{
    var res = await studentService.GetAverageGradeAsync(id);
    return Ok(res);
}

[HttpGet("{id}/attendance")]
public async Task<IActionResult> GetAttendance(int id) 
{
    var res = await studentService.GetAttendancePercentageAsync(id);
    return Ok(res);
}
}
