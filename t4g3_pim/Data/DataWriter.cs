using System;
using Npgsql;
using T4G3_PIM.Domain;

namespace T4G3_PIM.Data;

public class DataWriter
{
    private DatabaseConnection _dbConn;

    public DataWriter()
    {
        _dbConn = new();
    }

    public bool CreateProduct(Product product)
    {
        string statement = "INSERT INTO Products (name, category_id, status) VALUES (@name, @category_id, @status)";

        NpgsqlConnection connection = _dbConn.GetConnection();

        using(connection)
        {
            NpgsqlCommand command = new(statement, connection);

            command.Parameters.AddWithValue("@name", product.Name);
            command.Parameters.AddWithValue("@category_id", product.Category); //ændrede 6/5
            return command.ExecuteNonQuery() > 0;
        }
    }

    public void UpdateProduct(Product product)
    {
        string query = "UPDATE Products SET name=@name, category_id = @catId WHERE id=@id";
        NpgsqlConnection conn = _dbConn.GetConnection();

        try
        {
            if (conn.State == System.Data.ConnectionState.Closed)
            {
                conn.Open();
            }

            using (NpgsqlCommand command = new NpgsqlCommand(query, conn))
            {
                command.Parameters.AddWithValue("@name", product.Name);
                command.Parameters.AddWithValue("@catId", product.Category);               
                command.Parameters.AddWithValue("@id", product.ID);
                int rowsAffected = command.ExecuteNonQuery();
                Console.WriteLine($"Success: {rowsAffected} rows updated.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Database error: {ex.Message}");
        }
        finally
        {
            conn.Close();
        }
    }
}