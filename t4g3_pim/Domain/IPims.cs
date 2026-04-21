/* Interface containing functionality related to
the product information management system.
 */

using System.Collections.Generic;

namespace T4G3_PIM.Domain;

public interface IPims
{
    /// <summary>
    /// Used to retrieve data about a single product
    /// based on its product ID.
    /// </summary>
    /// <param name="productID">ID of the product.</param>
    /// <returns>
    /// If a product with the given ID exists: an object
    /// of type Product, otherwise null.
    /// </returns>
    Product? GetProduct(int productID);

    /// <summary>
    /// Used to retrieve data about all products.
    /// </summary>
    /// <returns>
    /// A list of objects of type Product representing
    /// all products in the PIM system.
    /// </returns>
    List<Product> GetAllProducts();

    /// <summary>
    /// Used to retrieve data about all products
    /// from a specific category.
    /// </summary>
    /// <param name="categoryName">Name of the category.</param>
    /// <returns>
    /// If a category with the given name exists: a list
    /// of objects of type Product representing products
    /// from the specified category, otherwise null.
    /// </returns>
    List<Product>? GetProductsFromCategory(string categoryName);

    /// <summary>
    /// Used to retrieve data about all products
    /// with a price in a specific range.
    /// </summary>
    /// <param name="from">Lower bound of range.</param>
    /// <param name="to">Upper bound of range.</param>
    /// <returns>
    /// A list of objects of type Product representing
    /// products with prices in the specified range.
    /// </returns>
    List<Product> GetProductsPriceRange(int from, int to);

    /// <summary>
    /// Used to retrieve a list of category names.
    /// </summary>
    /// <returns>
    /// A list of category names as strings.
    /// </returns>
    List<string> GetCategoryNames();
}