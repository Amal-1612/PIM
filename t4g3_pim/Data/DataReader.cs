/* Class that handles retrieving data
about products from the database.
 */

using System;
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

  /*  public Product GetProduct(int productID)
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

    /*public List<Product> GetAllProducts()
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
    }*/

    public Product? GetProduct(int productID)
    {
        string query = "SELECT * FROM products WHERE id = @id";
        NpgsqlConnection conn = _dbConn.GetConnection();

        try
        {
            if (conn.State != System.Data.ConnectionState.Open)
                conn.Open();

            using (NpgsqlCommand command = new(query, conn))
            {
                command.Parameters.AddWithValue("@id", productID);

                using (NpgsqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Product
                        {
                            ID = reader.GetInt32(reader.GetOrdinal("id")),
                            Name = reader.GetString(reader.GetOrdinal("name")),
                            Category = GetCategory(reader.GetInt32(reader.GetOrdinal("category_id")))
                        };
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Database error:{ex.Message }");
        }
        finally
        {
            conn.Close();
        }
        return null;
    }

    public List<Product> GetProductsFromCategory(string name)
    {
        List<Product> products = [];

        string query = "SELECT * FROM products WHERE name = @name";

        NpgsqlConnection conn = _dbConn.GetConnection();

        using (conn)
        {
            NpgsqlCommand command = new(query, conn);

            command.Parameters.AddWithValue("@name", name);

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
                Product product = GetProduct(reader.GetInt32(reader.GetOrdinal("product_id")));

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
}