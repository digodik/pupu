using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace StudentMetaFramework.Tests.Tests
{
    public static class MiniTestRunner
    {
        public static List<TestResult> RunAllTestsFromAssembly(Assembly assembly)
        {
            var results = new List<TestResult>();

            var types = assembly.GetTypes()
                .Where(t => t.GetCustomAttribute<TestFixtureAttribute>() != null)
                .ToArray();

            foreach (var type in types)
            {
                var testMethods = type.GetMethods(BindingFlags.Public | BindingFlags.Instance)
                    .Where(m => m.GetCustomAttribute<TestAttribute>() != null
                                && m.GetParameters().Length == 0)
                    .ToArray();

                foreach (var method in testMethods)
                {
                    var result = new TestResult
                    {
                        TestClassName = type.Name,
                        TestName = method.Name
                    };

                    try
                    {
                        var instance = Activator.CreateInstance(type)
                                      ?? throw new InvalidOperationException(
                                          $"Не вдалося створити екземпляр типу {type.FullName}.");

                        method.Invoke(instance, null);

                        result.IsSuccess = true;
                    }
                    catch (TargetInvocationException tie)
                    {
                        result.IsSuccess = false;
                        result.ErrorMessage = tie.InnerException?.Message ?? tie.Message;
                    }
                    catch (Exception ex)
                    {
                        result.IsSuccess = false;
                        result.ErrorMessage = ex.Message;
                    }

                    results.Add(result);
                }
            }

            return results;
        }
    }
}
