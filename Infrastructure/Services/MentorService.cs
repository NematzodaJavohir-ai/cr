using System;
using Dapper;
using Domain.Entities;
using Infrastructure.Context;
using Infrastructure.Interfaces;
using Npgsql;
namespace Infrastructure.Services;
public class MentorService : IMentorService
{
    private readonly DataContext dbconnection = new();

    public async Task<string> CreateMentorAsync(Mentor mentor)
    {
        if (string.IsNullOrWhiteSpace(mentor.FirstName)) return "Failed: FirstName is required.";
        if (string.IsNullOrWhiteSpace(mentor.LastName)) return "Failed: LastName is required.";
        if (string.IsNullOrWhiteSpace(mentor.Phone)) return "Failed: Phone is required.";
        if (string.IsNullOrWhiteSpace(mentor.Email)) return "Failed: Email is required.";

        try
        {
            using var connection = dbconnection.GetDbConnection();
            var sql = @"insert into mentors(firstname,lastname,phone,email,createddate)
                        values(@FirstName,@LastName,@Phone,@Email,@CreatedDate)";
            var result = await connection.ExecuteAsync(sql, mentor);
            return result > 0
                ? "Success: Mentor Created Successfully!"
                : "Failed: To Create Mentor";
        }
        catch (Npgsql.PostgresException ex)
        {
            if (ex.SqlState == "23505") 
            {
                return "Error: Mentor with this Email or Phone already exists";
            }
            if (ex.SqlState == "23502") 
            {
                return $"Error: Required field is missing - ({ex.ColumnName})";
            }
            return $"Error: Database Error: {ex.Message}";
        }
        catch (Exception ex)
        {
            return $"Error: System Error: {ex.Message}";
        }
    }

    public async Task<string> DeleteMentorAsync(int id)
    {
        if (id <= 0) return "Failed: Invalid ID.";
        try
        {
            using var connection = dbconnection.GetDbConnection();
            var sql = "delete from mentors where id = @Id";
            var result = await connection.ExecuteAsync(sql, new { Id = id });
            return result > 0
                ? "Success: Mentor Deleted Successfully!"
                : $"Failed: Mentor with ID {id} not found.";
        }
        catch (Exception ex)
        {
            return $"Error: System Error: {ex.Message}";
        }
    }
    public async Task<Mentor?> GetMentorByIdAsync(int id)
    {
        if (id <= 0) return null;
        try
        {
            using var connection = dbconnection.GetDbConnection();
            var sql = "Select * from mentors where id = @Id";
            return await connection.QueryFirstOrDefaultAsync<Mentor>(sql, new { Id = id });
        }
        catch
        {
            return null;
        }
    }

    public async Task<List<Mentor>> GetMentorsAsync()
    {
        try
        {
            using var connection = dbconnection.GetDbConnection();
            var sql = "select * from mentors";
            var result = await connection.QueryAsync<Mentor>(sql);
            return result.ToList();
        }
        catch
        {
            return new List<Mentor>();
        }
    }
    public async Task<string> UpdateMentorAsync(int id, Mentor mentor)
    {
        if (id <= 0) return "Failed: Invalid ID.";
        if (string.IsNullOrWhiteSpace(mentor.FirstName)) return "Failed: FirstName is required.";
        if (string.IsNullOrWhiteSpace(mentor.Phone)) return "Failed: Phone is required.";

        try
        {
            using var connection = dbconnection.GetDbConnection();
            var sql = @"update mentors set firstname = @FirstName,
                        lastname = @LastName, phone = @Phone, email = @Email where id = @Id";
            var result = await connection.ExecuteAsync(sql, new
            {
                mentor.FirstName,
                mentor.LastName,
                mentor.Phone,
                mentor.Email,
                Id = id
            });
            return result > 0
                ? "Success: Mentor Updated Successfully!"
                : $"Failed: Mentor with ID {id} not found.";
        }
        catch (Npgsql.PostgresException ex)
        {
            if (ex.SqlState == "23505") return "Error: Email or Phone is already taken by another mentor";
            return $"Error: Database Error: {ex.Message}";
        }
        catch (Exception ex)
        {
            return $"Error: System Error: {ex.Message}";
        }
    }
}