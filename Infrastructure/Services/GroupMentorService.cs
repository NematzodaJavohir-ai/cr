using System;
using Dapper;
using Domain.Entities;
using Infrastructure.Context;
using Infrastructure.Interfaces;
using Npgsql;

namespace Infrastructure.Services;

public class GroupMentorService : IGroupMentorService
{
    private readonly DataContext dbconnection = new();

    public async Task<string> AddMentorToGroupAsync(GroupMentor groupMentor)
    {
        if (groupMentor.MentorId <= 0 || groupMentor.GroupId <= 0) 
            return "Failed: MentorId and GroupId are required.";

        try
        {
            using var connection = dbconnection.GetDbConnection();
            var sql = @"insert into groupmentors(mentorid, groupid) 
                        values(@MentorId, @GroupId)";
            
            var result = await connection.ExecuteAsync(sql, groupMentor);
            
            return result > 0 
                ? "Success: Mentor assigned to group successfully!" 
                : "Failed: Could not assign mentor to group.";
        }
        catch (PostgresException ex)
        {
            if (ex.SqlState == "23503") 
                return "Error: Invalid MentorId or GroupId. One of them does not exist in the database.";
            
            return $"Error: Database problem - {ex.Message}";
        }
        catch (Exception ex)
        {
            return $"Error: System failure - {ex.Message}";
        }
    }

    public async Task<string> DeleteGroupMentorAsync(int id)
    {
        if (id <= 0) return "Failed: Invalid ID provided.";
        
        try
        {
            using var connection = dbconnection.GetDbConnection();
            var sql = "delete from groupmentors where id = @Id";
            var result = await connection.ExecuteAsync(sql, new { Id = id });
            
            return result > 0 
                ? "Success: Group mentor deleted successfully!" 
                : $"Failed: GroupMentor with ID {id} not found.";
        }
        catch (Exception ex)
        {
            return $"Error: System failure during deletion - {ex.Message}";
        }
    }
    public async Task<GroupMentor?> GetByGroupIdAsync(int groupId)
    {
        if (groupId <= 0) return null;
        try
        {
            using var connection = dbconnection.GetDbConnection();
            var sql = @"
                SELECT 
                    GroupMentors.Id, 
                    GroupMentors.MentorId, 
                    GroupMentors.GroupId, 
                    Mentors.FirstName, 
                    Mentors.LastName, 
                    Groups.Name AS GroupName
                FROM GroupMentors
                JOIN Mentors ON GroupMentors.MentorId = Mentors.Id
                JOIN Groups ON GroupMentors.GroupId = Groups.Id
                WHERE GroupMentors.GroupId = @GroupId";

            return await connection.QueryFirstOrDefaultAsync<GroupMentor>(sql, new { GroupId = groupId });
        }
        catch
        {
            return null;
        }
    }

    public async Task<List<GroupMentor>> GetGroupMentorsAsync()
    {
        try
        {
            using var connection = dbconnection.GetDbConnection();
            var sql = @"
                SELECT 
                    GroupMentors.Id, 
                    GroupMentors.MentorId, 
                    GroupMentors.GroupId, 
                    Mentors.FirstName, 
                    Mentors.LastName, 
                    Groups.Name AS GroupName
                FROM GroupMentors
                JOIN Mentors ON GroupMentors.MentorId = Mentors.Id
                JOIN Groups ON GroupMentors.GroupId = Groups.Id";

            var result = await connection.QueryAsync<GroupMentor>(sql);
            return result.ToList();
        }
        catch
        {
            return new List<GroupMentor>();
        }
    }
}