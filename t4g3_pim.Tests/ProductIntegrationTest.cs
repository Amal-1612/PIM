using NUnit.Framework; 
using T4G3_PIM.Data;

namespace T4G3_PIM.t4g3_pim.Tests;

public class ProductIntegrationTest
{
    [TestFixture]
    public class ProductIntegrationTests
    {
        private DataReader _reader;

        [SetUp]
        public void Setup()
        {
            // Points to test DB container on port 5434
            var conn = new DatabaseConnection("localhost", 5434, "pim_db_test", "pim", "pim");
            _reader = new DataReader(conn);
        }
        
        [Test]
        public void GetProducts_ReturnsAllProducts()
        {
            var products = _reader.GetProducts();
            Assert.That(products, Is.Not.Empty);
            Assert.That(products.Count, Is.EqualTo(5)); // matches seed_test.sql
        }

        [Test]
        public void GetProductsFromCategory_Electronics_ReturnsTwoProducts()
        {
            var products = _reader.GetProductsFromCategory("Electronics");
            Assert.That(products.Count, Is.EqualTo(2));
        }

        [Test]
        public void GetProductsPriceRange_Returns_CorrectProducts()
        {
            var products = _reader.GetProductsPriceRange(200, 1000);
            Assert.That(products, Has.Count.EqualTo(2)); 
        }

        [Test]
        public void GetProduct_ValidId_ReturnsProduct()
        {
            var product = _reader.GetProduct(1);
            Assert.That(product, Is.Not.Null);
            Assert.That(product!.Name, Is.EqualTo("Laptop Pro 15"));
        }

        [Test]
        public void GetProduct_InvalidId_ReturnsNull()
        {
            var product = _reader.GetProduct(9999);
            Assert.That(product, Is.Null);
        }
    }
}