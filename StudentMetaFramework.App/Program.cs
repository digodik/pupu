using StudentMetaFramework.Core.Mapping;
using StudentMetaFramework.Core.Models;
using StudentMetaFramework.Core.Validation;
using StudentMetaFramework.Tests.Tests;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentMetaFramework.App
{   
    internal class Program
    {
        private static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("______ Тести ______");
            Console.WriteLine();

            MiniValidator.ValidationErrorFound += message =>
            {
                Console.WriteLine("[Validation error event] " + message);
            };

            Console.WriteLine("Крок 1: запуск тестів...");

            var testsAssembly = typeof(ValidationTests).Assembly;
            var testResults = MiniTestRunner.RunAllTestsFromAssembly(testsAssembly);

            var total = testResults.Count;
            var passed = testResults.Count(r => r.IsSuccess);
            var failed = total - passed;

            foreach (var result in testResults)
            {
                var status = result.IsSuccess ? "[PASS]" : "[FAIL]";
                Console.WriteLine($"{status} {result.TestClassName}.{result.TestName}");

                if (!result.IsSuccess && !string.IsNullOrWhiteSpace(result.ErrorMessage))
                {
                    Console.WriteLine("       " + result.ErrorMessage);
                }
            }

            Console.WriteLine();
            Console.WriteLine($"Усього тестів: {total}, пройшло: {passed}, провалено: {failed}");
            Console.WriteLine();


            

            Console.WriteLine("______ Перевірка User ______");
            const string csvPath = "users.csv";

            if (!File.Exists(csvPath))
            {
                Console.WriteLine("Файл users.csv не знайдено. Створюємо приклад...");

                File.WriteAllLines(csvPath, new[]
                {
                "username,email,age", 
                "Alice,alice@example.com,25", 
                ",missingname@ex.com,20", 
                "Bob,bademail,17", 
                "Chris,chris@example.com,30"
                });

                Console.WriteLine("Створено демонстраційний файл users.csv у поточній директорії.");
                Console.WriteLine();
            }

            var users = CsvMapper.LoadFromCsv<User>(csvPath);

            Console.WriteLine($"Імпортовано записів: {users.Count}");
            Console.WriteLine();

            Console.WriteLine("Валідація імпортованих користувачів..");

            int validCount = 0;
            int invalidCount = 0;

            foreach (var user in users)
            {
                var errors = MiniValidator.Validate(user);

                if (errors.Count == 0)
                {
                    validCount++;
                    Console.WriteLine(
                        $"Користувач '{user.UserName}' валідний. IsAdult={user.IsAdult}\n");
                }
                else
                {
                    invalidCount++;
                    Console.WriteLine();
                    Console.WriteLine(
                        $"Користувач '{user.UserName ?? "<без імені>"}' має помилки:");

                    foreach (var error in errors)
                    {
                        Console.WriteLine(" - " + error);
                    }
                    Console.WriteLine();
                }
            }


            Console.WriteLine();
            Console.WriteLine("______ Підсумок валідації ______");
            Console.WriteLine($"Валідних записів: {validCount}");
            Console.WriteLine($"Невалідних записів: {invalidCount}");

            Console.WriteLine();
            Console.WriteLine("Натисніть Enter для завершення...");
            Console.ReadLine();







            Console.WriteLine();
            Console.WriteLine("\n______ Валідація товарів ______");
            Console.WriteLine();

            const string productsPath = "products.csv";

            if (!File.Exists(productsPath))
            {
                Console.WriteLine("Файл products.csv не знайдено. Створюємо приклад...");

                File.WriteAllLines(productsPath, new[]
                {
                    "name,category,weight,price",
                    "iPhone15,Electronics,0.22,1200",
                    "iPhone22,Electronics,0.2,",
                    "Bread,Food,,40",
                    "Bread,,0.12,40",
                    "Monitor,Electronics,4,300",
                    ",Electronics,155,200",
                });

                Console.WriteLine("Створено демонстраційний файл products.csv.");
                Console.WriteLine();
            }

            var products = CsvMapper.LoadFromCsv<Product>(productsPath);

            Console.WriteLine($"Імпортовано товарів: {products.Count}");
            Console.WriteLine();

            int validProducts = 0;
            int invalidProducts = 0;

            foreach (var product in products)
            {
                var errors = MiniValidator.Validate(product);

                if (errors.Count == 0)
                {
                    validProducts++;
                    Console.WriteLine(
                        $"Товар '{product.Name}' валідний. Price={product.Price}");
                }
                else
                {
                    invalidProducts++;

                    Console.WriteLine();
                    Console.WriteLine($"Товар '{product.Name ?? "<без назви>"}' має помилки:");

                    foreach (var error in errors)
                    {
                        Console.WriteLine(" - " + error);
                    }
                }

                Console.WriteLine();
            }

            Console.WriteLine("______ Підсумок товарів ______");
            Console.WriteLine($"Валідних товарів: {validProducts}");
            Console.WriteLine($"Невалідних товарів: {invalidProducts}");
            Console.WriteLine();
            Console.WriteLine("Натисніть Enter для завершення...");
            Console.ReadLine();



        }
    }
}
