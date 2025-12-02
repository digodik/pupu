using StudentMetaFramework.Core.Mapping;
using StudentMetaFramework.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentMetaFramework.Tests.Tests
{
    [TestFixture]
    public class MapperTests
    {
        [Test]
        public void CsvMapper_Maps_Username_Correctly()
        {
            var tempFile = Path.GetTempFileName();

            try
            {
                File.WriteAllLines(tempFile, new[]
                {
                    "username,email,age",
                    "alice,alice@example.com,25"
                });

                var users = CsvMapper.LoadFromCsv<User>(tempFile);

                if (users.Count != 1)
                {
                    throw new Exception("Очікували 1 користувача після мапінгу.");
                }

                if (users[0].UserName != "alice")
                {
                    throw new Exception("UserName не був змаплений коректно.");
                }
            }
            finally
            {
                if (File.Exists(tempFile))
                {
                    File.Delete(tempFile);
                }
            }
        }

        [Test]
        public void CsvMapper_Maps_Email_Correctly()
        {
            var tempFile = Path.GetTempFileName();

            try
            {
                File.WriteAllLines(tempFile, new[]
                {
                    "username,email,age",
                    "alice,alice@example.com,25"
                });

                var users = CsvMapper.LoadFromCsv<User>(tempFile);

                if (users.Count != 1)
                {
                    throw new Exception("Очікували 1 користувача після мапінгу.");
                }

                if (users[0].Email != "alice@example.com")
                {
                    throw new Exception("Email не був змаплений коректно.");
                } 
            }
            finally
            {
                if (File.Exists(tempFile))
                {
                    File.Delete(tempFile);
                }
            }
        }

        [Test]
        public void CsvMapper_Maps_Product_Correctly()
        {
            var tempFile = Path.GetTempFileName();

            try
            {
                File.WriteAllLines(tempFile, new[]
                {
                    "name,category,weight,price",
                    "Monitor,Electronics,4,300"
                });

                var products = CsvMapper.LoadFromCsv<Product>(tempFile);

                if (products.Count != 1)
                {
                    throw new Exception("Очікували 1 продукт після мапінгу.");
                }

                if (products[0].Name != "Monitor")
                {
                    throw new Exception("Name не був змаплений коректно.");
                }
                    
                if (products[0].Price != 300)
                {
                    throw new Exception("Price не був змаплений коректно.");
                }   
            }
            finally
            {
                if (File.Exists(tempFile))
                {
                    File.Delete(tempFile);
                }  
            }
        }


    }
}