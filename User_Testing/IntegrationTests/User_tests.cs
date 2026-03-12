using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using User_Api_Testing.Model;
using User_Testing.Custom;

namespace User_Testing.IntegrationTests
{
    public class User_tests:IClassFixture<CustomWebApplicaationFactory>
    {
        private readonly HttpClient _client;

        public User_tests(CustomWebApplicaationFactory factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task GetAllUsers_ReturnCorrectRsult()
        {
            var res = await _client.GetAsync("/api/users");
            Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        }

        [Fact]
        public async Task GetUserByid_ReturnCorrectResult()
        {
            var user = new User
            {
                UserName = "vishal",
                Age = 26
            };

            await _client.PostAsJsonAsync("/api/users", user);
            var res = await _client.GetAsync("/api/users/1");
            Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        }


        [Fact]
        public async Task CreateUser_ReturnCorrectResult()
        {
            var user = new User
            {
                UserName = "Vishal",
                Age = 26
            };

          var res =   await _client.PostAsJsonAsync("/api/users", user);
            Assert.Equal(HttpStatusCode.Created, res.StatusCode);
        }
    }
}
