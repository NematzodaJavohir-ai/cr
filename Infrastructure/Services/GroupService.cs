using Group = Domain.Entities.Group;
using System;
using Infrastructure.Context;
using Infrastructure.Interfaces;
using Dapper;
using Domain.DTOs;

namespace Infrastructure.Services;

public class GroupService : IGroupService
{
    private readonly DataContext dbconnection = new();

    public async Task<string> CreateGroupAsync(Group group)
    {
        if (string.IsNullOrWhiteSpace(group.Name)) return "Failed: GroupName is required";
        if (group.StartDate > group.EndDate) return "Failed: StartDate cannot be greater than EndDate";
        
        try
        {
            using var connection = dbconnection.GetDbConnection();
            var sql = @"insert into groups(name,statusid,startdate,enddate,createddate)
                      values(@Name,@StatusId,@StartDate,@EndDate,@CreatedDate)";
            var result = await connection.ExecuteAsync(sql, group);
            return result > 0
                ? "Success: Group Created Successfully"
                : "Failed: To Create Group";
        }
        catch (Npgsql.PostgresException ex)
        {
            if (ex.SqlState == "23503")
            {
                return "Error: Invalid StatusId. Status does not exist";
            }
            return $"Error: Database Error: {ex.Message}";
        }
        catch (Exception ex)
        {
            return $"Error: System Error: {ex.Message}";
        }
    }

    public async Task<string> DeleteGroupAsync(int id)
    {
        if (id <= 0) return "Failed: Invalid ID.";

        try
        {
            using var connection = dbconnection.GetDbConnection();
            var countSql = "select count(*) from studentgroups where groupid = @Id";
            var studentsCount = await connection.ExecuteScalarAsync<int>(countSql, new { Id = id });
            if (studentsCount > 0)
            {
                return "Failed: Cannot delete group. It has students.";
            }
            var sql = "delete from groups where id = @Id";
            var result = await connection.ExecuteAsync(sql, new { Id = id });

            return result > 0
                ? "Success: Group Deleted Successfully!"
                : $"Failed: Group with ID {id} not found.";
        }
        catch (Exception ex)
        {
            return $"Error: System Error: {ex.Message}";
        }
    }

    public async Task<Group?> GetGroupByIdAsync(int id)
    {
        if (id <= 0) return null;
        try
        {
            using var connection = dbconnection.GetDbConnection();
            var sql = @"select * from groups where id = @Id";
            var group = await connection.QueryFirstOrDefaultAsync<Group>(sql, new { id = id });
            return group;
        }
        catch
        {
            return null;
        }
    }
    public async Task<List<Group>> GetGroupsAsync()
    {
        try
        {
            using var connection = dbconnection.GetDbConnection();
            var sql = @"select * from groups";
            var groups = await connection.QueryAsync<Group>(sql);
            return groups.ToList();
        }
        catch
        {
            return new List<Group>();
        }
    }

    public async Task<string> UpdateGroupAsync(int id, Group group)
    {
        try
        {
            using var connection = dbconnection.GetDbConnection();
            var sql = @"update groups set name=@Name,
                        statusid=@StatusId,startdate=@StartDate,enddate=@EndDate,
                        createddate=@CreatedDate where id = @Id";

            var updategroup = await connection.ExecuteAsync(sql, new
            {
                group.Name,
                group.StartDate,
                group.StatusId,
                group.EndDate,
                group.CreatedDate,
                Id = id
            });
            return updategroup > 0
                ? "Success: Group Updated Successfully!"
                : $"Failed: Group with ID {id} not found.";
        }
        catch (Exception ex)
        {
            return $"Error: System Error: {ex.Message}";
        }
    }
    public async Task<List<TopStudentDTo>> GetTopStudentsByGroupAsync(int groupId)
{
    try
    {
        using var connection = dbconnection.GetDbConnection();
        var sql = @"
            select 
                s.firstname, 
                s.lastname, 
                avg(pb.grade) as avggrade
            from progressbook pb
            join students s on pb.studentid = s.id
            where pb.groupid = @groupid
            group by s.id, s.firstname, s.lastname
            order by avggrade desc
            limit 5";
        
        var result = await connection.QueryAsync<TopStudentDTo>(sql, new { groupid = groupId });
        return result.ToList();
    }
    catch
    {
        return new List<TopStudentDTo>();
    }
}
}