using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentMetaFramework.Core.Validation
{
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
    internal class RangeAttribute : ValidationAttribute
    {
        public double Min { get; }
        public double Max { get; }

        public RangeAttribute(double min, double max)
        {
            if (max < min) throw new ArgumentOutOfRangeException(nameof(max));
            Min = min;
            Max = max;
        }

        public override string? Validate(object? value, string propertyName)
        {
            if (value is null) return null;

            try
            {
                var number = Convert.ToDouble(value);
                if (number < Min || number > Max)
                {
                    return $"{propertyName}: повинно бути між {Min} та {Max}.";
                }
            }
            catch
            {
                return $"{propertyName}: має недійсне числове значення.";
            }

            return null;
        }
    }
}
