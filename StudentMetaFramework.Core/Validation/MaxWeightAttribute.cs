using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentMetaFramework.Core.Validation
{
    internal class MaxWeightAttribute : ValidationAttribute
    {
        public double Min { get; }
        public double Max { get; }

        public MaxWeightAttribute(double max)
        {
            if (max <= 0) throw new ArgumentOutOfRangeException(nameof(max));
            Min = 0;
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
                    return $"{propertyName}: вага має бути до {Max} кг.";
                }
            }
            catch
            {
                return $"{propertyName} - не числове значення.";
            }

            return null;
        }
    }
}

