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
    
    // Constructor Overload (accepting injected database connection):
    public DataReader(DatabaseConnection dbConn)
    {
        _dbConn = dbConn;
    }
    
    //For one product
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
                            Category = GetCategory(reader.GetInt32(reader.GetOrdinal("category")))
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
    
    //Multiple products (Tilføjet 03/05/26):
    public List<Product> GetProducts()
    {
        var products = new List<Product>();
        
        string query = "SELECT * FROM products";
        using NpgsqlConnection conn = _dbConn.GetConnection();

        try
        {
            if (conn.State != System.Data.ConnectionState.Open)
                conn.Open();
            
            using (NpgsqlCommand command = new(query, conn))
            using (NpgsqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    products.Add(new Product
                    {
                        ID = reader.GetInt32(reader.GetOrdinal("id")),
                        Name = reader.GetString(reader.GetOrdinal("name")),
                        Category = GetCategory(reader.GetInt32(reader.GetOrdinal("category_id"))),
                        Status = reader.GetString(reader.GetOrdinal("status")) //status
                    });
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

        return products;
    }
    

    // FIX: was filtering on products.name instead of categories.name
    public List<Product> GetProductsFromCategory(string categoryName)
    {
        var products = new List<Product>();

        string query = @"
            SELECT p.id, p.name, p.category_id
            FROM products p
            JOIN categories c ON c.id = p.category_id
            WHERE c.name = @name";

        using NpgsqlConnection conn = _dbConn.GetConnection();
        using NpgsqlCommand command = new(query, conn);

        command.Parameters.AddWithValue("@name", categoryName);

        using NpgsqlDataReader reader = command.ExecuteReader();

        while (reader.Read())
        {
            products.Add(new Product
            {
                ID       = reader.GetInt32(reader.GetOrdinal("id")),
                Name     = reader.GetString(reader.GetOrdinal("name")),
                Category = GetCategory(reader.GetInt32(reader.GetOrdinal("category_id")))
            });
        }

        return products;
    }

    public List<Product> GetProductsPriceRange(int from, int to)
    {
        var products = new List<Product>();

        string query = @"
            SELECT DISTINCT p.id, p.name, p.category_id
            FROM products p
            JOIN prices pr ON pr.product_id = p.id
            WHERE pr.value >= @from AND pr.value <= @to";

        using NpgsqlConnection conn = _dbConn.GetConnection();
        using NpgsqlCommand command = new(query, conn);

        command.Parameters.AddWithValue("@from", from);
        command.Parameters.AddWithValue("@to", to);

        using NpgsqlDataReader reader = command.ExecuteReader();

        while (reader.Read())
        {
            products.Add(new Product
            {
                ID       = reader.GetInt32(reader.GetOrdinal("id")),
                Name     = reader.GetString(reader.GetOrdinal("name")),
                Category = GetCategory(reader.GetInt32(reader.GetOrdinal("category_id")))
            });
        }

        return products;
    }

    public Category? GetCategory(int id)
    {
        string query = "SELECT * FROM categories WHERE id = @id";

        using NpgsqlConnection conn = _dbConn.GetConnection();
        using NpgsqlCommand command = new(query, conn);

        command.Parameters.AddWithValue("@id", id);

        using NpgsqlDataReader reader = command.ExecuteReader();

        if (!reader.Read()) return null;

        return new Category
        {
            ID          = reader.GetInt32(reader.GetOrdinal("id")),
            Name        = reader.GetString(reader.GetOrdinal("name")),
            Description = reader.IsDBNull(reader.GetOrdinal("description"))
                          ? string.Empty
                          : reader.GetString(reader.GetOrdinal("description"))
        };
    }

    public List<string> GetCategoryNames()
    {
        var names = new List<string>();

        string query = "SELECT name FROM categories";

        using NpgsqlConnection conn = _dbConn.GetConnection();
        using NpgsqlCommand command = new(query, conn);
        using NpgsqlDataReader reader = command.ExecuteReader();

        while (reader.Read())
            names.Add(reader.GetString(reader.GetOrdinal("name")));

        return names;
    }
    
    //Har tilføjet GetCategories, GetPrices, GetSpecifications & GetSuppliers til søgning:

    public List<Category> GetCategories()
    {
        var list = new List<Category>();
        using NpgsqlConnection conn = _dbConn.GetConnection();
        using NpgsqlCommand command = new("SELECT * FROM categories", conn);
        using NpgsqlDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new Category
            {
                ID = reader.GetInt32(reader.GetOrdinal("id")),
                Name = reader.GetString(reader.GetOrdinal("name")),
                Description = reader.IsDBNull(reader.GetOrdinal("description"))
                    ? string.Empty
                    : reader.GetString(reader.GetOrdinal("description"))
            });
        }
        return list;
    }

    public List<Prices> GetPrices()
    {
        var list = new List<Prices>();
        using NpgsqlConnection conn = _dbConn.GetConnection();
        using NpgsqlCommand command = new("SELECT * FROM prices", conn);
        using NpgsqlDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new Prices
            {
                ID        = reader.GetInt32(reader.GetOrdinal("id")),
                ProductID = reader.GetInt32(reader.GetOrdinal("product_id")),
                Value     = reader.GetDecimal(reader.GetOrdinal("value"))
            });
        }
        return list;
    }

    public List<Specifications> GetSpecifications()
    {
        var list = new List<Specifications>();
        using NpgsqlConnection conn = _dbConn.GetConnection();
        using NpgsqlCommand command = new("SELECT * FROM specifications", conn);
        using NpgsqlDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new Specifications
            {
                ID        = reader.GetInt32(reader.GetOrdinal("id")),
                ProductID = reader.GetInt32(reader.GetOrdinal("product_id")),
                Key       = reader.GetString(reader.GetOrdinal("specification_key")),
                Value     = reader.GetString(reader.GetOrdinal("value"))
            });
        }
        return list;
    }

    public List<Suppliers> GetSuppliers()
    {
        var list = new List<Suppliers>();
        using NpgsqlConnection conn = _dbConn.GetConnection();
        using NpgsqlCommand command = new("SELECT * FROM suppliers", conn);
        using NpgsqlDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new Suppliers
            {
                ID    = reader.GetInt32(reader.GetOrdinal("id")),
                Name  = reader.GetString(reader.GetOrdinal("name")),
                Phone = reader.IsDBNull(reader.GetOrdinal("phone"))
                    ? string.Empty
                    : reader.GetString(reader.GetOrdinal("phone"))
            });
        }
        return list;
    }
}
