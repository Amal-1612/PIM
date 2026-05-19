using Npgsql;

namespace T4G3_PIM.Data;

public class DatabaseConnection
{
    private string _host = "localhost";
    private int _port = 5433;
    private string _database = "pim_db";
    private string _username = "pim";
    private string _password = "pim"; // Change this to your password.
    private string _connectionString;

    // Constructor initializes connection string.
    public DatabaseConnection()
    {
        _connectionString = $"Host={_host};Port={_port};Database={_database};" +
                            $"Username={_username};Password={_password};" +
                            $"Trust Server Certificate=true;"; 
    }
    
    //Constructor enables to find another port which isn't "5433"
    public DatabaseConnection(string host, int port, string database, string username, string password)
    {
        _host = host;
        _port = port;
        _database = database;
        _username = username;
        _password = password;
        _connectionString = $"Host={_host};Port={_port};Database={_database};" +
                            $"Username={_username};Password={_password};" +
                            $"Trust Server Certificate=true;";
    }

    public NpgsqlConnection GetConnection()
    {
        return new NpgsqlConnection(_connectionString);
    }

    // Create, open and return new connection.
    /*public NpgsqlConnection GetConnection()
    {
        NpgsqlConnection connection = new(_connectionString);

        connection.Open();
        return connection;
    }*/
}