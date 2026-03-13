using FluentAssertions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using User_Api_Testing.Model;
using User_Api_Testing.Services;

namespace User_Testing.IntegrationTests
{
    public class FluentAssertion_tests
    {
        [Fact]
        public void BasicAssertion()
        {
            int res = 5;

            //assert equality check if result is equal or not
            res.Should().Be(5);  //passes if result is 5
            //res.Should().NotBe(5); //passes if result !=5

            //boolean
            bool flag = false;
            //flag.Should().BeTrue();  //passes if flag is true
            flag.Should().BeFalse();  //passes if flag is false

        }

        [Fact]
        public void NullChecks()
        {
            object obj = null;
            obj.Should().BeNull();  //passes if obj is null

            obj = new object();
            obj.Should().NotBeNull();  //passes if obj is not null
        }


        [Fact]
        public void StringAssertions()
        {
            string name = "Hello FluentAssertions World";

            name.Should().Contain("Hello");  //checcks if a string starts with "hello"
            name.Should().EndWith("d");   //checks if a string ends with "a"
            name.Should().MatchRegex(@"^Hello. *Worlds$");  //checks regex match

        }


        [Fact]
        public void NumericAssertions()
        {
            int value = 10;
            //value.Should().BePositive();  //Passes if no>0

            //value.Should().BeNegative();  //passes if no<0
            //value.Should().BeLessThan(10);  //passes if no <10
            value.Should().BeGreaterThan(9);  //pases if no>9
            value.Should().BeInRange(5, 10);  //passes if no is between 5,8
        }


        [Fact]
        public void CollectionAssertions()
        {
            var numbers = new List<int> { 1, 2,2, 3, 4, 5, 6 };
            numbers.Should().Contain(4);  //passes if list cintains 20
            numbers.Should().HaveCount(7); //passes if list has exactly 4 items
           // numbers.Should().OnlyHaveUniqueItems();  //passes if no duplicate value present
            //numbers.Should().NotContain(3);  //passes if list does not contain 3
            numbers.Should().BeInAscendingOrder();  //passes if list is in ascending order
            numbers.Should().OnlyContain(x => x > 0);

        }

        [Fact]
        public void ObjectAssertion()
        {
            var actual = new User { Age = 26, UserName = "Vishal", UserId = 1 };
            var expected = new User { Age = 26, UserName = "Vishal", UserId = 1 };

            //compare all properties automatically
            actual.Should().BeEquivalentTo(expected);

            //ignore certain properties
            actual.Should().BeEquivalentTo(expected, options => options.Excluding(u => u.UserName));

            //match using a predicate
            actual.Should().Match<User>(u => u.Age > 18 && u.UserName.StartsWith("V"));

        }

        [Fact]
        public void ExeptionAssertion()
        {
            //Action that throws exception
            Action act = () => throw new InvalidOperationException("Invalid Operation");

            //assert that exception is thrown
            act.Should().Throw<InvalidOperationException>()
                .WithMessage("Invalid Operation");

            //assert inner exception
            Action actWithInner = () => throw new InvalidOperationException("Outer", new ArgumentNullException());
            actWithInner.Should().Throw<InvalidOperationException>()
                .WithInnerException<ArgumentNullException>();
        }

        //async exception testing
        [Fact]
        public async Task AsyncTaskException()
        {
            Func<Task> act = async () =>
            {
                await Task.Delay(10);
                throw new TimeoutException("Timeout Occured");
            };

            await act.Should().ThrowAsync<TimeoutException>()
                .WithMessage("Timeout Occured");
        }

        //DAtetime assertion
        [Fact]
        public void DatetimeAssertion()
        {
            var date = DateTime.Now.AddMinutes(-5);
            //date.Should().BeAfter(DateTime.Now);  //pass if date is less than now
            //Console.WriteLine( date.Should().BeAfter(DateTime.Now.AddHours(-1))); //passes if date > 1hour ago
            date.Should().BeCloseTo(DateTime.Now, TimeSpan.FromMinutes(10));  //within 10 mins
        }

        //Praactical example with service simullation 
        [Fact]
        public void OrderServiceExample()
        {
            var orderService = new OrderService();
            var customer = new User { UserName = "Alice", Age = 25 };

            var order = orderService.CreateOrder(customer, 3);

            // Validate order object
            order.Should().NotBeNull();                    // Order object should exist
            order.Customer.Should().BeEquivalentTo(customer); // Customer matches
            order.Items.Should().HaveCount(3);            // 3 items ordered
            order.TotalAmount.Should().BePositive();      // Total amount > 0
        }

        // Dummy service for example
        public class OrderService
        {
            public Order CreateOrder(User customer, int itemCount)
            {
                var items = Enumerable.Range(1, itemCount).Select(i => $"Item{i}").ToList();
                return new Order
                {
                    Customer = customer,
                    Items = items,
                    TotalAmount = itemCount * 10
                };
            }
        }

        public class Order
        {
            public User Customer { get; set; }
            public List<string> Items { get; set; }
            public decimal TotalAmount { get; set; }
        }


    }
}
