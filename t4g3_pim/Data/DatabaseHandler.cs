/* Class responsible for reading from
and writing to the database.
 */

using System;
using System.Collections.Generic;
using Npgsql;
using T4G3_PIM.Domain;


namespace T4G3_PIM.Data;

public class DatabaseHandler
{
    private static DatabaseHandler? _instance;
    private DatabaseConnection _dbConn;

    private DatabaseHandler() => _dbConn = new DatabaseConnection();

    public static DatabaseHandler GetInstance()
    {
        if (_instance == null)
        {
            _instance = new DatabaseHandler();
        }

        return _instance;
    }

    public Product? GetProduct(int productID)
    {
        string query = "SELECT * FROM products WHERE id = @id";

        NpgsqlConnection conn = _dbConn.GetConnection();

        using (conn)
        {
            NpgsqlCommand command = new(query, conn);

            command.Parameters.AddWithValue("@id", productID);

            NpgsqlDataReader reader = command.ExecuteReader();

            reader.Read();

            Product product = new Product
            {
                ID = reader.GetInt32(reader.GetOrdinal("id")),
                Name = reader.GetString(reader.GetOrdinal("name")),
                Category = GetCategory(reader.GetInt32(reader.GetOrdinal("category_id")))
            };

            return product;
        }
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

    public List<Product>? GetProductsFromCategory(string name)
    {
        List<Product> products = [];

        string query = "SELECT product_id FROM categories WHERE name = @name";

        NpgsqlConnection conn = _dbConn.GetConnection();

        using (conn)
        {
            NpgsqlCommand command = new(query, conn);

            command.Parameters.AddWithValue("@name", name);

            NpgsqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                Product? product = GetProduct(reader.GetInt32(reader.GetOrdinal("product_id")));

                if (product != null) products.Add(product);
            }
        }

        return products;
    }

    public List<Product> GetProductsPriceRange(int from, int to)
    {
        List<Product> products = [];

        string query = "SELECT product_id FROM prices WHERE value >= @from AND value <= @to";

        NpgsqlConnection conn = _dbConn.GetConnection();

        using (conn)
        {
            NpgsqlCommand command = new(query, conn);

            command.Parameters.AddWithValue("@from", from);
            command.Parameters.AddWithValue("@to", to);

            NpgsqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                Product? product = GetProduct(reader.GetInt32(reader.GetOrdinal("product_id")));

                if (product != null) products.Add(product);
            }
        }

        return products;
    }

    public List<string> GetCategoryNames()
    {
        List<string> names = [];

        string query = "SELECT name FROM categories";

        NpgsqlConnection conn = _dbConn.GetConnection();

        using (conn)
        {
            NpgsqlCommand command = new(query, conn);

            NpgsqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                string name = reader.GetString(reader.GetOrdinal("name"));

                names.Add(name);
            }

            return names;
        }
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
                command.Parameters.AddWithValue("@catId", product.Category.ID);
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