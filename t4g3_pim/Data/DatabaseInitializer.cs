using System;
using System.IO;
using Npgsql;

namespace T4G3_PIM.Data;

public class DatabaseInitializer
{
    private readonly DatabaseConnection _dbConn;
    private readonly string _initPath = "init.sql";
    private readonly string _seedPath = "seed.sql";


    public DatabaseInitializer()
    {
        _dbConn = new DatabaseConnection();
    }

    public void Run()
    {
        if (TablesExists()) return;
        
        ExecuteFile(_initPath);
        ExecuteFile(_seedPath);
    }

    private bool TablesExists()
    {
        using var conn = _dbConn.GetConnection();
        conn.Open();
        
        using var cmd = new NpgsqlCommand($"SELECT COUNT(*) FROM information_schema.tables WHERE table_schema = 'public'", conn);
        var result = Convert.ToInt32(cmd.ExecuteScalar());
        return result > 0;
    }
    
    /*private bool TablesExists()
    {
        using var conn = _dbConn.GetConnection();
        using var cmd = new NpgsqlCommand(
            "SELECT COUNT(*) FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'products'",
            conn);
       
        return (long)cmd.ExecuteScalar() > 0;
    }*/

    private void ExecuteFile(string path)
    {
        if (!File.Exists(path))
        {
            Console.WriteLine($"File {path} not found");
            return; 
        }
        
        string sql = File.ReadAllText(path);
        
        using var conn = _dbConn.GetConnection();
        using var cmd = new NpgsqlCommand(sql, conn);
        cmd.ExecuteNonQuery();
    }
}