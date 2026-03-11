using System;
using Domain.Entities;

namespace Infrastructure.Interfaces;

public interface IStudentService
{
  Task<string>CreateStudentAsync(Student student);
  Task<List<Student>>GetStudentsAsync();
  Task<Student?>GetStudentByIdAsync(int id);
  Task<string>UpdateStudentAsync(int id,Student student);
  Task<string> DeleteStudentAsync(int id);
  Task<decimal> GetAverageGradeAsync(int id);
Task<double> GetAttendancePercentageAsync(int id);
}
