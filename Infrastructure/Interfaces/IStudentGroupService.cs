using System;
using Domain.Entities;

namespace Infrastructure.Interfaces;

public interface IStudentGroupService
{
    Task<string> AddStudentToGroupAsync(StudentGroup studentGroup);
    Task<string> DeleteStudentFromGroupAsync(int studentId, int groupId);
    Task<List<StudentGroup>> GetStudentGroupsAsync();
    Task<List<StudentGroup>> GetStudentsByGroupIdAsync(int groupId);
}
