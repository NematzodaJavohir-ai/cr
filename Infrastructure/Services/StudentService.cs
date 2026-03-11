using System;
using Dapper;
using Domain.Entities;
using Infrastructure.Context;
using Infrastructure.Interfaces;
using Npgsql;

namespace Infrastructure.Services;

public class StudentService : IStudentService
{
    private readonly DataContext dbconnection = new();

    public async Task<string> CreateStudentAsync(Student student)
    {
        if (string.IsNullOrWhiteSpace(student.FirstName)) return "Failed: FirstName is required";
        if (string.IsNullOrWhiteSpace(student.LastName)) return "Failed: LastName is required";
        if (string.IsNullOrWhiteSpace(student.Phone)) return "Failed: Phone is required";
        if (string.IsNullOrWhiteSpace(student.Email)) return "Failed: Email is required";

        try
        {
            using var connection = dbconnection.GetDbConnection();
            var sql = @"insert into students(firstname,lastname,phone,email,createddate)
                        values(@FirstName,@LastName,@Phone,@Email,@CreatedDate)";
            var result = await connection.ExecuteAsync(sql, student);
            return result > 0
            ? "Success: Student Created Successfully!"
            : "Failed: To Create Student";
        }
        catch (Npgsql.PostgresException ex)
        {
            if (ex.SqlState == "23505") return "Error: Student with this Email or Phone already exists";
            if (ex.SqlState == "23502") return $"Error: Required field is missing - ({ex.ColumnName})";
            return $"Error: Database Error: {ex.Message}";
        }
        catch (Exception ex)
        {
            return $"Error: System Error: {ex.Message}";
        }
    }

    public async Task<string> DeleteStudentAsync(int id)
    {
        if (id <= 0) return "Failed: Invalid ID";
        try
        {
            using var connection = dbconnection.GetDbConnection();
            var sql = "delete from students where id = @Id";
            var result = await connection.ExecuteAsync(sql, new { Id = id });
            return result > 0
                ? "Success: Student Deleted Successfully!"
                : $"Failed: Student with ID {id} not found";
        }
        catch (Exception ex)
        {
            return $"Error: System Error: {ex.Message}";
        }
    }

    public async Task<Student?> GetStudentByIdAsync(int id)
    {
        if (id <= 0) return null;
        try
        {
            using var connection = dbconnection.GetDbConnection();
            var sql = "Select * from students where id = @Id";
            return await connection.QueryFirstOrDefaultAsync<Student>(sql, new { Id = id });
        }
        catch
        {
            return null;
        }
    }

    public async Task<List<Student>> GetStudentsAsync()
    {
        try
        {
            using var connection = dbconnection.GetDbConnection();
            var sql = "select * from students";
            var result = await connection.QueryAsync<Student>(sql);
            return result.ToList();
        }
        catch
        {
            return new List<Student>();
        }
    }

    public async Task<string> UpdateStudentAsync(int id, Student student)
    {
        if (id <= 0) return "Failed: Invalid ID.";
        if (string.IsNullOrWhiteSpace(student.FirstName)) return "Failed: FirstName is required.";
        if (string.IsNullOrWhiteSpace(student.Phone)) return "Failed: Phone is required.";

        try
        {
            using var connection = dbconnection.GetDbConnection();
            var sql = @"update students set firstname = @FirstName,
                        lastname = @LastName, phone = @Phone, email = @Email where id = @Id";
            var updatedStudent = await connection.ExecuteAsync(sql, new
            {
                student.FirstName,
                student.LastName,
                student.Phone,
                student.Email,
                Id = id
            });
            return updatedStudent > 0
            ? "Success: Student Updated Successfully!"
            : $"Failed: Student with ID {id} not found.";
        }
        catch (Npgsql.PostgresException ex)
        {
            if (ex.SqlState == "23505") return "Error: Email or Phone is already taken by another student";
            return $"Error: Database Error: {ex.Message}";
        }
        catch (Exception ex)
        {
            return $"Error: System Error: {ex.Message}";
        }
    }
    public async Task<decimal> GetAverageGradeAsync(int id)
{
    try
    {
        using var connection = dbconnection.GetDbConnection();
        var sql = "select avg(grade) from progressbook where studentid = @id";
        return await connection.ExecuteScalarAsync<decimal>(sql, new { id = id });
    }
    catch
    {
        return 0;
    }
}

public async Task<double> GetAttendancePercentageAsync(int id)
{
    try
    {
        using var connection = dbconnection.GetDbConnection();
        var sql = "select avg(isattended::int) * 100 from progressbook where studentid = @id";
        
        var result = await connection.ExecuteScalarAsync<double>(sql, new { id = id });
        return Math.Round(result, 2);
    }
    catch
    {
        return 0;
    }
}
}