using AutoFixture;
using AutoFixture.Xunit2;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using User_Api_Testing.Controllers;
using User_Api_Testing.Model;
using User_Api_Testing.Services;

namespace User_Testing.IntegrationTests
{
    public class ProductTests
    {
        public static IEnumerable<Object[]> ProductData()
        {
            var products = Enumerable.Range(1, 100)
                .Select(i => new Product
                {
                    ProductId = i,
                    ProductName = $"product{i}",
                    Price = i * 10
                }).ToList();
            yield return new object[] { products };
        }


        //autofixture
        [Fact]
        public void ShoulldCreate_Product()
        {
            var fixture = new Fixture();
            var product = fixture.Create<Product>();
            Assert.NotNull(product);
        }


        //memberdata
        [Theory]
        [MemberData(nameof(ProductData))]
        public void ShouldReturn_100_CorrectRecords(List<Product> products)
        {
            Assert.Equal(100, products.Count);
        }

        [Theory]
        [AutoData]
        public void Test_AutoFixture_products(Product product)
        {
            Assert.NotNull(product);
        }


        [Fact]
        public void TEst_Autofixture_Using_Moq()
        {
            var fixture = new Fixture();
            var products = fixture.CreateMany<Product>(100).ToList();
            var mockservice = new Mock<IProductService>();
            mockservice.Setup(x=>x.GetProducts())
                .Returns(products);

            var controller = new ProductController(mockservice.Object);
            var res = controller.GetAllProducts();
            var okres = Assert.IsType<OkObjectResult>(res);
            var data = Assert.IsType<List<Product>>(okres.Value);
            Assert.Equal(100, data.Count);
        }

        //using moq
        [Theory]
        [MemberData(nameof(ProductData))]
        public void Controller_return_CorrectResult(List<Product> products)
        {
            var mockservice = new Mock<IProductService>();

            mockservice.Setup(x=>x.GetProducts())
                .Returns(products);
            var controller = new ProductController(mockservice.Object);

            var result = controller.GetAllProducts();

            var okresult = Assert.IsType<OkObjectResult>(result);

            var res = Assert.IsType<List<Product>>(okresult.Value);

            Assert.Equal(products.Count,res.Count);
        }

      

    }
}
