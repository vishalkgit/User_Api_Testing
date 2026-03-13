using AutoFixture;
using AutoFixture.Xunit2;
using FluentAssertions;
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
        //creating dummy data for api tessting for using memberdata 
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
        //ex of autofixture
        public void ShoulldCreate_Product()
        {
            var fixture = new Fixture();
            var product = fixture.Create<Product>();
            Assert.NotNull(product);
        }


        //memberdata
        [Theory] //tells that we can test multiple data 
        [MemberData(nameof(ProductData))] //allows us to pass large or complex data 
        public void ShouldReturn_100_CorrectRecords(List<Product> products)
        {
            Assert.Equal(100, products.Count);
        }

        [Theory]
        [AutoData] //Attribute for Automatically generating test data 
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
            mockservice.Setup(x => x.GetProducts())
                .Returns(products);

            var controller = new ProductController(mockservice.Object);
            var res = controller.GetAllProducts();
            var okres = Assert.IsType<OkObjectResult>(res);
            var data = Assert.IsType<List<Product>>(okres.Value);
            Assert.Equal(100, data.Count);
        }


        //verify:Checks if method was actually called or not
        [Fact]
        public void Verify_Should_Call_service()
        {
            var fixture = new Fixture();
            var products = fixture.CreateMany<Product>().ToList();
            var mockservice = new Mock<IProductService>();
            mockservice.Setup(x => x.GetProducts())
                .Returns(products);

            var controller = new ProductController(mockservice.Object);
            controller.GetAllProducts();
            mockservice.Verify(x => x.GetProducts(), Times.Once);
        }


        //membar data using moq
        [Theory]
        [MemberData(nameof(ProductData))]
        public void Controller_return_CorrectResult(List<Product> products)
        {
            var mockservice = new Mock<IProductService>();

            mockservice.Setup(x => x.GetProducts())
                .Returns(products);
            var controller = new ProductController(mockservice.Object);

            var result = controller.GetAllProducts();

            var okresult = Assert.IsType<OkObjectResult>(result);

            var res = Assert.IsType<List<Product>>(okresult.Value);

            Assert.Equal(products.Count, res.Count);
        }

        //exception
        [Fact]
        public void Should_Throw_Exception()
        {
            var mockservice = new Mock<IProductService>();
            mockservice.Setup(x => x.GetProducts())
                .Throws(new Exception("Database Exception"));

            var controller = new ProductController(mockservice.Object);

            Assert.Throws<Exception>(()=> controller.GetAllProducts());
        }


        //doing FluentAssertions
        [Fact]
        public void Testing_FluentAssertions_Should_ReturnCorrect_Result()
        {
            var fixture = new Fixture();

            var products = fixture.CreateMany<Product>(100).ToList();
            products.Should().HaveCount(100);
            products.Should().NotBeEmpty();
           
        }
    }
}
