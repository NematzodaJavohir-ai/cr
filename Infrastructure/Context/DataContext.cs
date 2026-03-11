using System;
using System.Data;
using Npgsql;

namespace Infrastructure.Context;

public class DataContext
{
    private readonly string connectionString=@$"Host=localhost; Port=5432; Username=postgres; Database=crmwebapi; Password=18122006";
    public IDbConnection GetDbConnection()
    {
         var connection=new NpgsqlConnection (connectionString);
        connection.Open();
        return connection;
    }
}
