/* Class that handles retrieving data
about products from the database.
 */

using Npgsql;
using T4G3_PIM.Domain;
using System.Collections.Generic;

namespace T4G3_PIM.Data;

public class DataReader
{
    private DatabaseConnection _dbConn;

    public DataReader()
    {
        _dbConn = new DatabaseConnection();
    }

    public List<Product> GetAllProducts()
    {
        List<Product> products = [];

        string query = "SELECT * FROM products";

        NpgsqlConnection conn = _dbConn.GetConnection();

        using (conn)
        {
            NpgsqlCommand command = new(query, conn);

            NpgsqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                Product product = new Product
                {
                    ID = reader.GetInt32(reader.GetOrdinal("id")),
                    Name = reader.GetString(reader.GetOrdinal("name")),
                    Category = GetCategory(reader.GetInt32(reader.GetOrdinal("category_id")))
                };

                products.Add(product);
            }
        }

        return products;
    }

    public Category GetCategory(int id)
    {
        string query = "SELECT * FROM categories WHERE id = @id";

        NpgsqlConnection conn = _dbConn.GetConnection();

        using (conn)
        {
            NpgsqlCommand command = new(query, conn);

            command.Parameters.AddWithValue("@id", id);

            NpgsqlDataReader reader = command.ExecuteReader();

            reader.Read();

            Category category = new Category
            {
                ID = reader.GetInt32(reader.GetOrdinal("id")),
                Name = reader.GetString(reader.GetOrdinal("name")),
                Description = reader.GetString(reader.GetOrdinal("description"))
            };

            return category;
        }
    }
}