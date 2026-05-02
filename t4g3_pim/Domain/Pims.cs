/* API for the PIM system.
 */

using System.Collections.Generic;
using T4G3_PIM.Data;

namespace T4G3_PIM.Domain;

public class Pims : IPims
{
    private DatabaseHandler _dbHandler;

    public Pims() => _dbHandler = DatabaseHandler.GetInstance();

    public Product? GetProduct(int productID)
    {
        return _dbHandler.GetProduct(productID);
    }

    public List<Product> GetAllProducts()
    {
        return _dbHandler.GetAllProducts();
    }

    public List<Product>? GetProductsFromCategory(string categoryName)
    {
        return _dbHandler.GetProductsFromCategory(categoryName);
    }

    public List<Product> GetProductsPriceRange(int from, int to)
    {
        return _dbHandler.GetProductsPriceRange(from, to);
    }

    public List<string> GetCategoryNames()
    {
        return _dbHandler.GetCategoryNames();
    }
}