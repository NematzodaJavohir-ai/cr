using System;
using Domain.Entities;

namespace Infrastructure.Interfaces;

public interface IGroupMentorService
{
    Task<string> AddMentorToGroupAsync(GroupMentor groupMentor);
    Task<string> DeleteGroupMentorAsync(int id);
    Task<List<GroupMentor>> GetGroupMentorsAsync();
    Task<GroupMentor?> GetByGroupIdAsync(int groupId);
}
