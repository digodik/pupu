using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentMetaFramework.Core.Validation
{
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
    public class StringLengthAttribute : ValidationAttribute
    {
        public int Min { get; }
        public int Max { get; }


        public StringLengthAttribute(int min, int max)
        {
            if (min < 0) throw new ArgumentOutOfRangeException(nameof(min));
            if (max < min) throw new ArgumentOutOfRangeException(nameof(max));
            Min = min;
            Max = max;
        }

        public override string? Validate(object? value, string propertyName)
        {
            if (value is null) return null;
            if (value is not string s) return null;

            var length = s.Length;

            if (length < Min || length > Max)
                return $"{propertyName}: довжина має бути від {Min} до {Max} символів";

            return null;
        }


    }
}