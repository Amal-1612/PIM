using System.Collections.Generic;
using T4G3_PIM.Data;

namespace T4G3_PIM.Domain;

public class Pims : IPims
{
    private DataReader _reader;
    private DataWriter _writer;

    public Pims()
    {
        _reader = new();
        _writer = new();
    }

    public Product? GetProduct(int productID)
    {
        return _reader.GetProduct(productID);
    }

    public List<Product> GetAllProducts()
    {
        return _reader.GetProducts();
    }

    public List<Product>? GetProductsFromCategory(string categoryName)
    {
        return _reader.GetProductsFromCategory(categoryName);
    }

    public List<Product> GetProductsPriceRange(int from, int to)
    {
        return _reader.GetProductsPriceRange(from, to);
    }

    public List<string> GetCategoryNames()
    {
        return _reader.GetCategoryNames();
    }
}