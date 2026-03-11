using System;
using Dapper;
using Domain.Entities;
using Infrastructure.Context;
using Infrastructure.Interfaces;

namespace Infrastructure.Services;

public class TimeTableService : ITimeTableService
{
    private readonly DataContext dbconnection = new();

    public async Task<string> CreateTimeTableAsync(TimeTable timeTable)
    {
        if (timeTable.FromTime >= timeTable.ToTime)
            return "Failed: FromTime must be earlier than ToTime.";

        try
        {
            using var connection = dbconnection.GetDbConnection();

            var checkSql = "SELECT COUNT(1) FROM TimeTable WHERE GroupId = @GroupId AND DayOfWeek = @DayOfWeek";
            var exists = await connection.ExecuteScalarAsync<int>(checkSql, timeTable);
            
            if (exists > 0)
                return "Failed: This group already has a schedule for this day.";

            var sql = @"INSERT INTO TimeTable (GroupId, DayOfWeek, FromTime, ToTime, CreatedDate) 
                        VALUES (@GroupId, @DayOfWeek, @FromTime, @ToTime, CURRENT_TIMESTAMP)";
            
            var result = await connection.ExecuteAsync(sql, timeTable);
            return result > 0 
                ? "Success: TimeTable created successfully!" 
                : "Failed: To create timetable record.";
        }
        catch (Exception ex)
        {
            return $"Error: {ex.Message}";
        }
    }

    public async Task<string> UpdateTimeTableAsync(int id, TimeTable timeTable)
    {
        if (timeTable.FromTime >= timeTable.ToTime)
            return "Failed: FromTime must be earlier than ToTime.";

        try
        {
            using var connection = dbconnection.GetDbConnection();
            var sql = @"UPDATE TimeTable SET GroupId = @GroupId, DayOfWeek = @DayOfWeek, 
                        FromTime = @FromTime, ToTime = @ToTime, UpdatedDate = CURRENT_TIMESTAMP 
                        WHERE Id = @Id";
            
            var result = await connection.ExecuteAsync(sql, new 
            {
                timeTable.GroupId,
                timeTable.DayOfWeek,
                timeTable.FromTime,
                timeTable.ToTime,
                Id = id
            });
            
            return result > 0 
                ? "Success: TimeTable updated successfully!" 
                : $"Failed: Record with ID {id} not found.";
        }
        catch (Exception ex)
        {
            return $"Error: {ex.Message}";
        }
    }

    public async Task<List<TimeTable>> GetTimeTablesAsync()
    {
        try
        {
            using var connection = dbconnection.GetDbConnection();
            var sql = @"SELECT tt.*, g.Name AS GroupName 
                        FROM TimeTable tt 
                        JOIN Groups g ON tt.GroupId = g.Id";
            var result = await connection.QueryAsync<TimeTable>(sql);
            return result.ToList();
        }
        catch
        {
            return new List<TimeTable>();
        }
    }

    public async Task<List<TimeTable>> GetTimeTableByGroupIdAsync(int groupId)
    {
        try
        {
            using var connection = dbconnection.GetDbConnection();
            var sql = @"SELECT tt.*, g.Name AS GroupName 
                        FROM TimeTable tt 
                        JOIN Groups g ON tt.GroupId = g.Id 
                        WHERE tt.GroupId = @GroupId";
            var result = await connection.QueryAsync<TimeTable>(sql, new { GroupId = groupId });
            return result.ToList();
        }
        catch
        {
            return new List<TimeTable>();
        }
    }

    public async Task<TimeTable?> GetTimeTableByIdAsync(int id)
    {
        try
        {
            using var connection = dbconnection.GetDbConnection();
            var sql = @"SELECT tt.*, g.Name AS GroupName 
                        FROM TimeTable tt 
                        JOIN Groups g ON tt.GroupId = g.Id 
                        WHERE tt.Id = @Id";
            return await connection.QueryFirstOrDefaultAsync<TimeTable>(sql, new { Id = id });
        }
        catch
        {
            return null;
        }
    }

    public async Task<string> DeleteTimeTableAsync(int id)
    {
        if (id <= 0) return "Failed: Invalid ID.";
        try
        {
            using var connection = dbconnection.GetDbConnection();
            var sql = "delete from timetable where id = @Id";
            var result = await connection.ExecuteAsync(sql, new { Id = id });
            
            return result > 0
                ? "Success: Deleted successfully!" 
                : $"Failed: Record with ID {id} not found.";
        }
        catch (Exception ex)
        {
            return $"Error: System Error - {ex.Message}";
        }
    }
}