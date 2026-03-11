using System;
using Dapper;
using Domain.Entities;
using Infrastructure.Context;
using Infrastructure.Interfaces;

namespace Infrastructure.Services;

public class ProgressBookService : IProgressBookService
{
    private readonly DataContext dbconnection = new();

    public async Task<string> AddProgressAsync(ProgressBook progress)
    {
        if (progress.Grade < 1 || progress.Grade > 100)
            return "Failed: Grade must be between 1 and 100.";

        if (progress.LateMinutes < 0 || progress.LateMinutes > 120)
            return "Failed: LateMinutes must be between 0 and 120.";

        try
        {
            using var connection = dbconnection.GetDbConnection();

            var studentCheck = "SELECT COUNT(1) FROM StudentGroups WHERE StudentId = @StudentId AND GroupId = @GroupId";
            var isingroup = await connection.ExecuteScalarAsync<int>(studentCheck, progress);
            if (isingroup == 0) return "Failed: Student is not in this group.";

            var scheduleCheck = "SELECT COUNT(1) FROM TimeTable WHERE GroupId = @GroupId";
            var hasSchedule = await connection.ExecuteScalarAsync<int>(scheduleCheck, progress);
            if (hasSchedule == 0) return "Failed: Group has no schedule.";

            var sql = @"INSERT INTO ProgressBook (StudentId, GroupId, MentorId, Grade, IsAttended, Date, Notes, LateMinutes) 
                        VALUES (@StudentId, @GroupId, @MentorId, @Grade, @IsAttended, @Date, @Notes, @LateMinutes)";

            var result = await connection.ExecuteAsync(sql, progress);
            return result > 0 
            ? "Success: Progress added successfully" 
            : "Failed: To add progress record";
        }
        catch (Exception ex)
        {
            return $"Error: {ex.Message}";
        }
    }

    public async Task<string> UpdateProgressAsync(int id, ProgressBook progress)
    {
        if (progress.Grade < 1 || progress.Grade > 100)
            return "Failed: Grade must be between 1 and 100.";

        if (progress.LateMinutes < 0 || progress.LateMinutes > 120)
            return "Failed: LateMinutes must be between 0 and 120.";

        try
        {
            using var connection = dbconnection.GetDbConnection();
            var sql = @"UPDATE ProgressBook 
                        SET Grade = @Grade, IsAttended = @IsAttended, Notes = @Notes, 
                            LateMinutes = @LateMinutes, UpdatedDate = CURRENT_TIMESTAMP 
                        WHERE Id = @Id";

            var result = await connection.ExecuteAsync(sql, new
            {
                progress.Grade,
                progress.IsAttended,
                progress.Notes,
                progress.LateMinutes,
                Id = id
            });

            return result > 0 
            ? "Success: Progress updated successfully" 
            : $"Failed: Progress record with ID {id} not found";
        }
        catch (Exception ex)
        {
            return $"Error: {ex.Message}";
        }
    }

    public async Task<List<ProgressBook>> GetProgressByStudentIdAsync(int id)
    {
        try
        {
            using var connection = dbconnection.GetDbConnection();
            var sql = @"SELECT pb.*, s.FirstName, s.LastName, g.Name AS GroupName 
                        FROM ProgressBook pb
                        JOIN Students s ON pb.StudentId = s.Id
                        JOIN Groups g ON pb.GroupId = g.Id
                        WHERE pb.StudentId = @Id";
            var result = await connection.QueryAsync<ProgressBook>(sql, new { Id = id });
            return result.ToList();
        }
        catch
        {
            return new List<ProgressBook>();
        }
    }

    public async Task<List<ProgressBook>> GetProgressByGroupIdAsync(int groupId)
    {
        try
        {
            using var connection = dbconnection.GetDbConnection();
            var sql = @"SELECT pb.*, s.FirstName, s.LastName, g.Name AS GroupName 
                        FROM ProgressBook pb
                        JOIN Students s ON pb.StudentId = s.Id
                        JOIN Groups g ON pb.GroupId = g.Id
                        WHERE pb.GroupId = @GroupId";
            var result = await connection.QueryAsync<ProgressBook>(sql, new { GroupId = groupId });
            return result.ToList();
        }
        catch
        {
            return new List<ProgressBook>();
        }
    }
}