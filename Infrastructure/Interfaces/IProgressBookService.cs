using System;
using Domain.Entities;

namespace Infrastructure.Interfaces;

public interface IProgressBookService
{
   Task<string> AddProgressAsync(ProgressBook progress);
    Task<string> UpdateProgressAsync(int id, ProgressBook progress);
    Task<List<ProgressBook>> GetProgressByStudentIdAsync(int id);
    Task<List<ProgressBook>> GetProgressByGroupIdAsync(int groupId);
}
