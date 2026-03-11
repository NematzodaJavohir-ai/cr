using System;
using Domain.Entities;

namespace Infrastructure.Interfaces;

public interface ITimeTableService
{
   Task<string> CreateTimeTableAsync(TimeTable timeTable);
    Task<string> UpdateTimeTableAsync(int id,TimeTable timeTable);
    Task<string> DeleteTimeTableAsync(int id);
    Task<List<TimeTable>> GetTimeTablesAsync();
    Task<List<TimeTable>> GetTimeTableByGroupIdAsync(int groupId);
    Task<TimeTable?> GetTimeTableByIdAsync(int id);
}
