using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentMetaFramework.Core.Validation
{
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
    public class RequiredAttribute : ValidationAttribute
    {
        public override string? Validate(object? value, string propertyName)
        {
            if (value is null) 
                return $"{propertyName}: не визначено.";

            if (value is string s && string.IsNullOrWhiteSpace(s))
            {
                return $"{propertyName}: не визначено.";
            }
            return null;
        }

    }
}
