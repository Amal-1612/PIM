/* Interface containing functionality related to
the product information management system.
 */

namespace t4g3_pim.Domain;

public interface IPims
{
    /// <summary>
    /// Used to retrieve data about a single product
    /// based on its product ID.
    /// </summary>
    /// <param name="productID">ID of the product.</param>
    /// <remarks>
    /// Product ID is a UUID.
    /// </remarks>
    /// <returns>
    /// If a product with the given ID exists: an object
    /// of type Product, otherwise null.
    /// </returns>
    Product? GetProduct(UUID productID);

    /// <summary>
    /// Used to retrieve data about all products.
    /// </summary>
    /// <returns>
    /// A list of objects of type Product representing
    /// all products in the PIM system.
    /// </returns>
    List<Product> GetProducts();

    /// <summary>
    /// Used to retrieve data about all products
    /// from a specific category.
    /// </summary>
    /// <param name="categoryID">ID of the category.</param>
    /// <returns>
    /// If a category of the given ID exists: a list of
    /// objects of type Product representing products
    /// from the specified category, otherwise null.
    /// </returns>
    List<Product>? GetProductsFromCategory(int categoryID);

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
    /// Used to retrieve data about products based
    /// on prespecified filtering options.
    /// </summary>
    /// <param name="filters">
    /// Key-value pairs of filtering options and values.
    /// </param>
    /// <remarks>
    /// FilterOption is an enumerated type
    /// representing filtering options.
    /// </remarks>
    /// <returns>
    /// If no errors occur: a list of objects
    /// of type Product, otherwise null.
    /// </returns>
    List<Product>? GetProducts(Dictionary<FilterOption, string> filters);
}