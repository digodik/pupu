using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentMetaFramework.Core.Validation
{
    public abstract class ValidationAttribute: Attribute
    {
        public abstract string? Validate(object? value, string propertyName);
    }
}
