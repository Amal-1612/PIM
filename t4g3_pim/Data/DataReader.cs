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
    
    // Constructor Overload (accepting injected database connection):
    public DataReader()
    {
        _dbConn = new DatabaseConnection();
    }

    
    //For one product
    public Product? GetProduct(int productID)
    {
        string query = @"SELECT p.id, p.name, p.category_id, c.name AS category_name, p.supplier_id, s.name AS supplier_name, p.status, pr.value AS price 
                     FROM public.products p 
                     LEFT JOIN categories c ON p.category_id = c.id
                     LEFT JOIN prices pr ON p.id = pr.product_id
                     LEFT JOIN suppliers s ON p.supplier_id = s.id
                     WHERE p.id = @id LIMIT 1";

        using (NpgsqlConnection conn = _dbConn.GetConnection())
        {
            try
            {
                conn.Open(); 

                using (NpgsqlCommand command = new(query, conn))
                {
                    command.Parameters.AddWithValue("@id", productID);

                    using (NpgsqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int catId = reader.GetInt32(reader.GetOrdinal("category_id"));
                        
                            var p = new Product
                            {
                                ID = reader.GetInt32(reader.GetOrdinal("id")),
                                Name = reader.GetString(reader.GetOrdinal("name")),
                                Price = reader.IsDBNull(reader.GetOrdinal("price")) ? 0m : reader.GetDecimal(reader.GetOrdinal("price")),
                                Status = reader["status"]?.ToString() ?? "Active",
                                Category = new Category
                                {
                                    ID = reader.GetInt32(reader.GetOrdinal("category_id")),
                                    Name = reader.IsDBNull(reader.GetOrdinal("category_name")) ? "No Category" : reader.GetString(reader.GetOrdinal("category_name")),
                                },
                                Suppliers = reader.IsDBNull(reader.GetOrdinal("supplier_id")) ? null : new Suppliers {ID = reader.GetInt32(reader.GetOrdinal("supplier_id")), Name = reader.IsDBNull(reader.GetOrdinal("supplier_name")) ? "None" :  reader.GetString(reader.GetOrdinal("supplier_name")),}
                            };
                            return p; 
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Database error: {ex.Message}");
            }
        } 

        return null; 
    }

    
    //Multiple products (Tilføjet 03/05/26):
    public List<Product> GetProducts()
    {
        var products = new List<Product>();

        string query = @"SELECT p.id, p.name, p.category_id, c.name AS category_name FROM products p LEFT JOIN categories c ON p.category_id = c.id ORDER BY p.id ASC";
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
                        Category = new Category
                        {
                            ID = reader.GetInt32(reader.GetOrdinal("category_id")),
                            Name = reader.IsDBNull(reader.GetOrdinal("category_name")) ? "No Category" : reader.GetString(reader.GetOrdinal("category_name")),
                        }
                    });
                }
            }
        }

        catch (Exception ex)
        {
            Console.WriteLine($"Database error:{ex.Message}");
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
        conn.Open();
        using NpgsqlCommand command = new(query, conn);

        command.Parameters.AddWithValue("@name", categoryName);

        using NpgsqlDataReader reader = command.ExecuteReader();

        while (reader.Read())
        {
            products.Add(new Product
            {
                ID = reader.GetInt32(reader.GetOrdinal("id")),
                Name = reader.GetString(reader.GetOrdinal("name")),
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
        conn.Open();
        using NpgsqlCommand command = new(query, conn);

        command.Parameters.AddWithValue("@from", from);
        command.Parameters.AddWithValue("@to", to);

        using NpgsqlDataReader reader = command.ExecuteReader();

        while (reader.Read())
        {
            products.Add(new Product
            {
                ID = reader.GetInt32(reader.GetOrdinal("id")),
                Name = reader.GetString(reader.GetOrdinal("name")),
                Category = GetCategory(reader.GetInt32(reader.GetOrdinal("category_id")))
            });
        }

        return products;
    }

    public Category? GetCategory(int id)
    {
        string query = "SELECT * FROM categories WHERE id = @id";

        using NpgsqlConnection conn = _dbConn.GetConnection();
        conn.Open();
        using NpgsqlCommand command = new(query, conn);

        command.Parameters.AddWithValue("@id", id);

        using NpgsqlDataReader reader = command.ExecuteReader();

        if (!reader.Read()) return null;

        return new Category
        {
            ID = reader.GetInt32(reader.GetOrdinal("id")),
            Name = reader.GetString(reader.GetOrdinal("name")),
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
        conn.Open();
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
        conn.Open();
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
        conn.Open();
        using NpgsqlCommand command = new("SELECT * FROM prices", conn);
        using NpgsqlDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new Prices
            {
                ID = reader.GetInt32(reader.GetOrdinal("id")),
                ProductID = reader.GetInt32(reader.GetOrdinal("product_id")),
                Value = reader.GetDecimal(reader.GetOrdinal("value"))
            });
        }

        return list;
    }

    public List<Specifications> GetSpecifications()
    {
        var list = new List<Specifications>();
        using NpgsqlConnection conn = _dbConn.GetConnection();
        conn.Open();
        using NpgsqlCommand command = new("SELECT * FROM specifications", conn);
        using NpgsqlDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new Specifications
            {
                ID = reader.GetInt32(reader.GetOrdinal("id")),
                ProductID = reader.GetInt32(reader.GetOrdinal("product_id")),
                Key = reader.GetString(reader.GetOrdinal("specification_key")),
                Value = reader.GetString(reader.GetOrdinal("value"))
            });
        }

        return list;
    }

    public List<Suppliers> GetSuppliers()
    {
        var list = new List<Suppliers>();
        using NpgsqlConnection conn = _dbConn.GetConnection();
        conn.Open();
        using NpgsqlCommand command = new("SELECT * FROM suppliers", conn);
        using NpgsqlDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new Suppliers
            {
                ID = reader.GetInt32(reader.GetOrdinal("id")),
                Name = reader.GetString(reader.GetOrdinal("name")),
                Phone = reader.IsDBNull(reader.GetOrdinal("phone"))
                    ? string.Empty
                    : reader.GetString(reader.GetOrdinal("phone"))
            });
        }

        return list;
    }

    public List<Specifications> GetSpecificationsFromProduct(int productId)
    {
        var list = new List<Specifications>();
        using NpgsqlConnection conn = _dbConn.GetConnection();

        try
        {
            if (conn.State == System.Data.ConnectionState.Closed)
            {
                conn.Open();
            }

            using NpgsqlCommand command = new("SELECT * FROM specifications WHERE product_id = @pid", conn);
            command.Parameters.AddWithValue("@pid", productId);

            using NpgsqlDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Specifications
                {
                    ID = reader.GetInt32(reader.GetOrdinal("id")),
                    ProductID = reader.GetInt32(reader.GetOrdinal("product_id")),
                    Key = reader.GetString(reader.GetOrdinal("specification_key")),
                    Value = reader.GetString(reader.GetOrdinal("value"))
                });
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }

        conn.Close();

        return list;
    }

    public List<ProductChange> GetProductHistory(int productId)
    {
        var list = new List<ProductChange>();
        using NpgsqlConnection conn = _dbConn.GetConnection();

        try
        {
            if (conn.State == System.Data.ConnectionState.Closed)
            {
                conn.Open();
            }
            
            string sql = "SELECT * FROM product_change WHERE product_id = @pid ORDER BY changed_at DESC";
            
            using NpgsqlCommand command = new("SELECT * FROM product_change ORDER BY changed_at DESC", conn);
            using NpgsqlDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new ProductChange
                {
                    ID = reader.GetInt32(reader.GetOrdinal("id")),
                    ProductID = reader.GetInt32(reader.GetOrdinal("product_id")),
                    Change = reader.GetString(reader.GetOrdinal("change")),
                    OldValue = reader.GetString(reader.GetOrdinal("old_value")),
                    NewValue = reader.GetString(reader.GetOrdinal("new_text")),
                    ChangedAt = reader.GetDateTime(reader.GetOrdinal("changed_at"))
                });
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
        
        conn.Close();
        
        return list;
    }
}
