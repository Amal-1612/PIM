using NUnit.Framework;
using Npgsql;
using T4G3_PIM.Data;
using T4G3_PIM.Domain;
 
namespace T4G3_PIM.t4g3_pim.Tests;
 

[TestFixture]
public class SimpleCrudIntegrationTests
{
    private const string Host     = "localhost";
    private const int    Port     = 5434;
    private const string Database = "pim_test_crud";
    private const string Username = "pim";
    private const string Password = "pim";
 
    private DatabaseConnection _dbConn = null!;
    private DataReader         _reader = null!;
    private DataWriter         _writer = null!;
 
    [SetUp]
    public void SetUp()
    {
        _dbConn = new DatabaseConnection(Host, Port, Database, Username, Password);
        _reader = new DataReader(_dbConn);
        _writer = new DataWriter(_dbConn);
        ResetDatabase();
    }
 
    // ── CREATE ────────────────────────────────────────────────────────────────
 
    [Test]
    public void CreateProduct_ValidProduct_CanBeReadBack()
    {
        var product = new Product
        {
            Name     = "Test Gadget",
            Category = _reader.GetCategory(1), // Electronics (seeded)
            Status   = "Active"
        };
 
        bool created = _writer.CreateProduct(product);
 
        Assert.That(created, Is.True);
        Assert.That(_reader.GetProducts().Any(p => p.Name == "Test Gadget"), Is.True);
    }
 
    // ── READ ──────────────────────────────────────────────────────────────────
 
    [Test]
    public void GetProducts_ReturnsAllSeededProducts()
    {
        var products = _reader.GetProducts();
 
        Assert.That(products.Count, Is.EqualTo(3));
    }
 
    [Test]
    public void GetProduct_ValidId_ReturnsCorrectProduct()
    {
        var product = _reader.GetProduct(1);
 
        Assert.That(product,               Is.Not.Null);
        Assert.That(product!.Name,         Is.EqualTo("Laptop Pro 15"));
        Assert.That(product.Category!.Name, Is.EqualTo("Electronics"));
    }
 
    // ── UPDATE ────────────────────────────────────────────────────────────────
 
    [Test]
    public void UpdateProduct_ChangeName_NameIsPersisted()
    {
        var product = _reader.GetProduct(1)!;
        product.Name = "Laptop Pro 15 Updated";
 
        _writer.UpdateProduct(product);
 
        Assert.That(_reader.GetProduct(1)!.Name, Is.EqualTo("Laptop Pro 15 Updated"));
    }
 
    // ── DELETE ────────────────────────────────────────────────────────────────
 
    [Test]
    public void DeleteProduct_ExistingId_ProductNoLongerExists()
    {
        // Delete via raw SQL until DataWriter.DeleteProduct() is implemented
        ExecuteRawSql("DELETE FROM prices WHERE product_id = 3; DELETE FROM products WHERE id = 3;");
 
        Assert.That(_reader.GetProduct(3), Is.Null);
        Assert.That(_reader.GetProducts().Count, Is.EqualTo(2));
    }
 
    // ── helpers ───────────────────────────────────────────────────────────────
 
    private void ResetDatabase()
    {
        ExecuteRawSql(@"
DELETE FROM specifications;
DELETE FROM prices;
DELETE FROM products;
DELETE FROM suppliers;
DELETE FROM categories;
 
ALTER SEQUENCE categories_id_seq RESTART WITH 1;
ALTER SEQUENCE products_id_seq   RESTART WITH 1;
ALTER SEQUENCE prices_id_seq     RESTART WITH 1;
ALTER SEQUENCE suppliers_id_seq  RESTART WITH 1;
 
INSERT INTO categories (id, name, description) VALUES
    (1, 'Electronics', 'Electronic devices and gadgets'),
    (2, 'Furniture',   'Home and office furniture');
 
INSERT INTO products (id, name, category_id, status) VALUES
    (1, 'Laptop Pro 15', 1, 'Active'),
    (2, 'DSLR Camera X', 1, 'Active'),
    (3, 'Office Chair',  2, 'Active');
 
INSERT INTO prices (product_id, value) VALUES
    (1, 999.99),
    (2, 499.99),
    (3, 149.99);
 
INSERT INTO suppliers (id, name, phone) VALUES
    (1, 'TechDistrib A/S', '+45 70 00 00 01');
");
    }
 
    private void ExecuteRawSql(string sql)
    {
        using var conn = _dbConn.GetConnection();
        using var cmd  = new NpgsqlCommand(sql, conn);
        cmd.ExecuteNonQuery();
    }
}
 
