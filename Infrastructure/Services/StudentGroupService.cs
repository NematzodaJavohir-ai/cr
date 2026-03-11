using System;
using Dapper;
using Domain.Entities;
using Infrastructure.Context;
using Infrastructure.Interfaces;
using Npgsql;

namespace Infrastructure.Services;

public class StudentGroupService : IStudentGroupService
{
    private readonly DataContext dbconnection = new();

    public async Task<string> AddStudentToGroupAsync(StudentGroup studentGroup)
    {
        if (studentGroup.StudentId <= 0 || studentGroup.GroupId <= 0)
            return "Failed: StudentId and GroupId are required";

        try
        {
            using var connection = dbconnection.GetDbConnection();
            var sql = "insert into studentgroups(studentid, groupid, joineddate) values(@StudentId, @GroupId, @JoinedDate)";

            var result = await connection.ExecuteAsync(sql, studentGroup);
            return result > 0 
                ? "Success: Student added to group successfully!" 
                : "Failed: To add student to group";
        }
        catch (PostgresException ex)
        {
            if (ex.SqlState == "23505")
            {
                 return "Error: This student is already in this group";
            }
            if (ex.SqlState == "23503") 
            {
                return "Error: Invalid StudentId or GroupId. One of them does not exist";
            }
            return $"Error: Database Error: {ex.Message}";
        }
        catch (Exception ex)
        {
            return $"Error: System Error: {ex.Message}";
        }
    }

    public async Task<string> DeleteStudentFromGroupAsync(int studentId, int groupId)
    {
        if (studentId <= 0 || groupId <= 0) return "Failed: Invalid ID provided.";
        try
        {
            using var connection = dbconnection.GetDbConnection();
            var sql = "delete from StudentGroups where StudentId = @StudentId and GroupId = @GroupId";
            var result = await connection.ExecuteAsync(sql, new { StudentId = studentId, GroupId = groupId });
            
            return result > 0 
                ? "Success: Student removed from group" 
                : "Failed: Student not found in this group";
        }
        catch (Exception ex)
        {
            return $"Error: System Error during deletion: {ex.Message}";
        }
    }

    public async Task<List<StudentGroup>> GetStudentGroupsAsync()
    {
        try
        {
            using var connection = dbconnection.GetDbConnection();
            var sql = @"
                SELECT sg.Id, sg.StudentId, sg.GroupId, sg.JoinedDate,
                       s.FirstName, s.LastName, g.Name AS GroupName
                FROM StudentGroups sg
                JOIN Students s ON sg.StudentId = s.Id
                JOIN Groups g ON sg.GroupId = g.Id";

            var result = await connection.QueryAsync<StudentGroup>(sql);
            return result.ToList();
        }
        catch
        {
            return new List<StudentGroup>();
        }
    }

    public async Task<List<StudentGroup>> GetStudentsByGroupIdAsync(int groupId)
    {
        if (groupId <= 0) return new List<StudentGroup>();
        try
        {
            using var connection = dbconnection.GetDbConnection();
            var sql = @"
                SELECT sg.Id, sg.StudentId, sg.GroupId, sg.JoinedDate,
                       s.FirstName, s.LastName, g.Name AS GroupName
                FROM StudentGroups sg
                JOIN Students s ON sg.StudentId = s.Id
                JOIN Groups g ON sg.GroupId = g.Id
                WHERE sg.GroupId = @GroupId";

            var result = await connection.QueryAsync<StudentGroup>(sql, new { GroupId = groupId });
            return result.ToList();
        }
        catch
        {
            return new List<StudentGroup>();
        }
    }
}