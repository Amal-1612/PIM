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
        string statement = "INSERT INTO Products (name, category_id) VALUES (@name, @category_id)";

        NpgsqlConnection connection = _dbConn.GetConnection();

        using(connection)
        {
            NpgsqlCommand command = new(statement, connection);

            command.Parameters.AddWithValue("@name", product.Name);
            command.Parameters.AddWithValue("@category_id", product.Category.ID);

            return command.ExecuteNonQuery() > 0;
        }
    }
}