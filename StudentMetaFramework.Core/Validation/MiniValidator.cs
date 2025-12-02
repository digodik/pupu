using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace StudentMetaFramework.Core.Validation
{
    public static class MiniValidator
    {
        public static event Action<string>? ValidationErrorFound;

        public static List<string> Validate(object obj)
        {
            if (obj is null) throw new ArgumentNullException(nameof(obj));

            var errors = new List<string>();
            var type = obj.GetType();
            var properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance);

            foreach (var property in properties)
            {
                var validationAttributes = property
                    .GetCustomAttributes<ValidationAttribute>(true)
                    .ToArray();

                if (validationAttributes.Length == 0) continue;

                var value = property.GetValue(obj);

                foreach (var attr in validationAttributes)
                {
                    var error = attr.Validate(value, property.Name);
                    if (!string.IsNullOrWhiteSpace(error))
                    {
                        errors.Add(error);
                        ValidationErrorFound?.Invoke(error);
                    }
                }
            }

            return errors;
        }
    }
}
