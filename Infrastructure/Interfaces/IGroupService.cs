using Group = Domain.Entities.Group;
using System;
using Domain.DTOs;

namespace Infrastructure.Interfaces;

public interface IGroupService
{
  Task<string> CreateGroupAsync(Group group);
    Task<List<Group>> GetGroupsAsync();
    Task<Group?> GetGroupByIdAsync(int id);
    Task<string> UpdateGroupAsync(int id, Group group);
    Task<string> DeleteGroupAsync(int id);
    Task<List<TopStudentDTo>> GetTopStudentsByGroupAsync(int groupId);
}
