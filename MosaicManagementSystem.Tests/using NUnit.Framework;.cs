using NUnit.Framework;
using System.Threading.Tasks;
using MosaicManagementSystem.Services;
using MosaicManagementSystem.Models;

namespace MosaicManagementSystem.Tests
{
    [TestFixture]
    public class ProductServiceTests
    {
        private ProductService _productService;

        [SetUp]
        public void Setup()
        {
            _productService = new ProductService();
        }

        [Test]
        public async Task CreateProductAsync_ValidProduct_CreatesSuccessfully()
        {
            // Arrange
            var product = new Product
            {
                Наименование = "Тестовая продукция",
                Тип = "Тестовый",
                МинЦена = 1000.50m,
                ВремяПроизводства = 10,
                Себестоимость = 500.25m,
                НомерЦеха = 1
            };

            // Act & Assert
            Assert.DoesNotThrowAsync(async () => await _productService.CreateProductAsync(product));
        }

        [Test]
        public async Task IsProductUsedInOrdersAsync_NonExistingProduct_ReturnsFalse()
        {
            // Arrange
            var nonExistingProductId = 9999;

            // Act
            var result = await _productService.IsProductUsedInOrdersAsync(nonExistingProductId);

            // Assert
            Assert.IsFalse(result);
        }
    }
}