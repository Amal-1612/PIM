using System;
using System.Collections.Generic;
using System.Linq;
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

        using (connection)
        {
            NpgsqlCommand command = new(statement, connection);

            command.Parameters.AddWithValue("@name", product.Name);
            command.Parameters.AddWithValue("@category_id", product.Category.ID);

            return command.ExecuteNonQuery() > 0;
        }
    }

    public void UpdateProduct(Product newProduct)
    {
        DataReader reader = new();
        Product? oldProduct = reader.GetProduct(newProduct.ID);
        
        if (oldProduct == null) return;
        
        NpgsqlConnection conn = _dbConn.GetConnection();

        try
        {
            if (conn.State == System.Data.ConnectionState.Closed) conn.Open();

            if (oldProduct != null)
            {
                ExecuteUpdate("UPDATE products SET name = @name, category_id = @category, supplier_id = @supId WHERE id = @id", conn,
                    new[]
                    {
                        ("@name", (object)newProduct.Name), ("@category", newProduct.Category.ID),
                        ("@id", newProduct.ID), ("@supId", newProduct.Suppliers != null ? (object)newProduct.Suppliers.ID : DBNull.Value)
                    });
                ExecuteUpdate("UPDATE prices SET value = @value WHERE product_id = @id", conn,
                    new[] { ("@value", (object)newProduct.Price), ("@id", newProduct.ID) });

                LogChange(newProduct.ID, "Name", oldProduct.Name, newProduct.Name, conn);
                LogChange(newProduct.ID, "Price", oldProduct.Price.ToString(), newProduct.Price.ToString(), conn);
                LogChange(newProduct.ID, "Category", oldProduct.Category.ID.ToString(),
                    newProduct.Category.ID.ToString(), conn);
                LogChange(newProduct.ID, "Supplier", oldProduct.Suppliers?.Name ?? "None", newProduct.Suppliers?.Name ?? "None", conn);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Update error: {ex.Message}");
        }
        finally
        {
            conn.Close();
        }
    }

    /*private void LogChange(int productId, string change, string? oldValue, string? newValue, NpgsqlConnection conn)
    {
        if (oldValue == newValue) return;

        if (conn.State == System.Data.ConnectionState.Closed) conn.Open();
        
        string sql =
            @"INSERT INTO product_change (product_id, change, old_value, new_text) VALUES (@pid, @change, @old, @new)";

        using (NpgsqlCommand command = new NpgsqlCommand(sql, conn))
        {
            command.Parameters.AddWithValue("@pid", productId);
            command.Parameters.AddWithValue("@change", change);
            command.Parameters.AddWithValue("@old", (object?)oldValue ?? DBNull.Value);
            command.Parameters.AddWithValue("@new", (object?)newValue ?? DBNull.Value);
            command.ExecuteNonQuery();
        }
    }*/

    private void ExecuteUpdate(string sql, NpgsqlConnection conn, (string, object)[] paramsList)
    {
        using (var command = new NpgsqlCommand(sql, conn))
        {
            foreach (var p in paramsList) command.Parameters.AddWithValue(p.Item1, p.Item2);
            command.ExecuteNonQuery();
        }
    }

    /*public void UpdateSpecifications(List<Specifications> newSpecs, List<Specifications> oldSpecs)
    {
        using NpgsqlConnection conn =  _dbConn.GetConnection();
        conn.Open();

        foreach (var newSpec in newSpecs)
        {
            var oldSpec = oldSpecs.FirstOrDefault(s => s.ID == newSpec.ID);

            if (oldSpec != null && oldSpec.Value != newSpec.Value)
            {
                string sql = "UPDATE specifications SET value = @value WHERE id = @id";
                using (NpgsqlCommand command = new NpgsqlCommand(sql, conn))
                {
                    command.Parameters.AddWithValue("@value", newSpec.Value);
                    command.Parameters.AddWithValue("@id", newSpec.ID);
                    command.ExecuteNonQuery();
                }
                LogChange(newSpec.ProductID, $"Specifications: {newSpec.Key}", oldSpec.Value, newSpec.Value, conn);
            }
        }
        conn.Close();
    }*/
    
    public void UpdateSpecifications(List<Specifications> newSpecs, List<Specifications> oldSpecs)
    {
        using NpgsqlConnection conn = _dbConn.GetConnection();
        conn.Open(); 

        foreach (var newSpec in newSpecs)
        {
            var oldSpec = oldSpecs.FirstOrDefault(s => s.ID == newSpec.ID);

            if (oldSpec != null && oldSpec.Value != newSpec.Value)
            {
                string sql = "UPDATE specifications SET value = @value WHERE id = @id";
                using (NpgsqlCommand command = new NpgsqlCommand(sql, conn))
                {
                    command.Parameters.AddWithValue("@value", newSpec.Value);
                    command.Parameters.AddWithValue("@id", newSpec.ID);
                    command.ExecuteNonQuery();
                }
                LogChange(newSpec.ProductID, $"Specs: {newSpec.Key}", oldSpec.Value, newSpec.Value, conn);
            }
        }
    }

    private void LogChange(int productId, string change, string? oldValue, string? newValue, NpgsqlConnection conn)
    {
        if (oldValue == newValue) return;
        
        if (conn.State == System.Data.ConnectionState.Closed) conn.Open();

        string sql = @"INSERT INTO product_change (product_id, change, old_value, new_text) VALUES (@pid, @change, @old, @new)";

        using (NpgsqlCommand command = new NpgsqlCommand(sql, conn))
        {
            command.Parameters.AddWithValue("@pid", productId);
            command.Parameters.AddWithValue("@change", change);
            command.Parameters.AddWithValue("@old", (object?)oldValue ?? DBNull.Value);
            command.Parameters.AddWithValue("@new", (object?)newValue ?? DBNull.Value);
            command.ExecuteNonQuery();
        }
    }
    
    public void UpdateSupplier(Suppliers supplier)
    {
        using NpgsqlConnection conn = _dbConn.GetConnection();
        conn.Open();
        
        string sql = "UPDATE suppliers SET name = @name, phone = @phone WHERE id = @id";
        using (NpgsqlCommand command = new NpgsqlCommand(sql, conn))
        {
            command.Parameters.AddWithValue("@name", supplier.Name);
            command.Parameters.AddWithValue("@phone", supplier.Phone);
            command.Parameters.AddWithValue("@id", supplier.ID);
            command.ExecuteNonQuery();
        }
        conn.Close();
    }
}