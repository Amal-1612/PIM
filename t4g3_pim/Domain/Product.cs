using System;
using T4G3_PIM.Data;

namespace T4G3_PIM.Domain;

public class Product: IFilterable
{
    public int ID { get; set; }
    public  string Status { get; set; } = "Active";
    public string Name { get; set; } = "";
    public Category Category { get; set; } = new();
    public decimal Price { get; set; }
    public string Description { get; set; } = "";
    public Suppliers? Suppliers { get; set; }
    
    public string[] GetFilterFields()
    {
        return new string[]
        {
            ID.ToString(), 
            Name, 
            Category?.Name,
            
        };
    }


    public static Product? RetriveProductFromDb(string id)
    {
        try
        {
            int Id = int.Parse(id);
            DataReader reader = new();
            
            return reader.GetProduct(Id);
        }
        catch(FormatException e)
        {
            Console.Error.WriteLine($"ID was formatted wrong: {e.Message}");
        }

        return null;
    }

    public static void SaveProductToDb(Product product)
    {
        T4G3_PIM.Data.DataWriter writer = new();
        writer.UpdateProduct(product);
    }
    
}