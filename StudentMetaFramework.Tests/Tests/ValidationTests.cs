using StudentMetaFramework.Core.Models;
using StudentMetaFramework.Core.Validation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentMetaFramework.Tests.Tests
{
    [TestFixture]
    public class ValidationTests
    {
        //User
        [Test]
        public void RequiredAttribute_Fails_On_Empty_UserName()
        {
            var user = new User
            {
                UserName = "",
                Email = "test@example.com",
                Age = 25
            };

            var errors = MiniValidator.Validate(user);

            if (!errors.Any(e => e.Contains("UserName", StringComparison.OrdinalIgnoreCase)))
            {
                throw new Exception("Очікували помилку для UserName, але її немає.");
            }
        }

        [Test]
        public void RangeAttribute_Works_For_Valid_Age()
        {
            var user = new User
            {
                UserName = "validUser",
                Email = "valid@example.com",
                Age = 30
            };

            var errors = MiniValidator.Validate(user);

            if (errors.Any(e => e.Contains("Age", StringComparison.OrdinalIgnoreCase)))
            {
                throw new Exception("Не очікували помилок для коректного Age, але вони є.");
            }
        }

        [Test]
        public void RequiredAttribute_Fails_On_Empty_Email()
        {
            var user = new User
            {
                UserName = "Alice",
                Email = "",
                Age = 18
            };

            var errors = MiniValidator.Validate(user);

            if (!errors.Any(e => e.Contains("Email", StringComparison.OrdinalIgnoreCase)))
            {
                throw new Exception("Очікували помилку Email, але її немає.");
            }
        }

        //Product
        [Test]
        public void MaxWeightAttribute_Fails_On_Too_Big_Weight()
        {
            var product = new Product
            {
                Name = "Phone",
                Category = "Electronics",
                Weight = 500,
                Price = 2000
            };

            var errors = MiniValidator.Validate(product);

            if (!errors.Any(e => e.Contains("weight", StringComparison.OrdinalIgnoreCase)))
            {
                throw new Exception("Очікували помилку MaxWeight, але її немає.");
            }
        }

        [Test]
        public void RequiredAttribute_Fails_On_Empty_Category()
        {
            var product = new Product
            {
                Name = "Laptop",
                Category = "",
                Weight = 100,
                Price = 5000
            };

            var errors = MiniValidator.Validate(product);

            if (!errors.Any(e => e.Contains("Category", StringComparison.OrdinalIgnoreCase)))
            {
                throw new Exception("Очікували помилку для Category, але її немає.");
            }
        }

        [Test]
        public void Product_Should_Be_Valid()
        {
            var product = new Product
            {
                Name = "Monitor",
                Category = "Electronics",
                Weight = 50,
                Price = 1540.5
            };

            var errors = MiniValidator.Validate(product);

            if (errors.Any(e => e.Contains("Price", StringComparison.OrdinalIgnoreCase)))
            {
                throw new Exception("Не очікували помилок для коректного Price, але вони є.");
            }
        }


    }
}