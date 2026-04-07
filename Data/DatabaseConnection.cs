using Npgsql;

namespace T4G3_PIM.Data;

public class DatabaseConnection
{
    private string _host = "localhost";
    private int _port = 5432;
    private string _database = "product_database";
    private string _username = "postgres";
    private string _password = "password"; // Change this to your password.
    private string _connectionString;

    // Constructor initializes connection string.
    public DatabaseConnection()
    {
        _connectionString = $"Host={_host};Port={_port};Database={_database};" +
                            $"Username={_username};Password={_password}";
    }

    // Create, open and return new connection.
    public NpgsqlConnection GetConnection()
    {
        NpgsqlConnection connection = new(_connectionString);

        connection.Open();
        
        return connection;
    }
}