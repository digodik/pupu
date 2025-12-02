using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentMetaFramework.Core.Validation
{

    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
    public class EmailAttribute : ValidationAttribute
    {
        public override string? Validate(object? value, string propertyName)
        {
            if (value is null)
                return null;

            if (value is not string s || string.IsNullOrWhiteSpace(s))
                return null;

            var atIndex = s.IndexOf('@');
            if (atIndex <= 0 || atIndex == s.Length - 1)
            {
                return $"{propertyName}: некоректна email-адреса.";
            }

            return null;
        }

    }
}
