using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace StudentMetaFramework.Core.Mapping
{
    public class CsvMapper
    {
        public static List<T> LoadFromCsv<T>(string filePath) where T : new()
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException("CSV файл не знайдено.", filePath);
            }

            var lines = File.ReadAllLines(filePath, Encoding.UTF8)
                .Where(l => !string.IsNullOrWhiteSpace(l))
                .ToArray();

            if (lines.Length < 2)
            {
                return new List<T>();
            }

            var header = SplitCsvLine(lines[0]);
            var headerIndexByName = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            for (var i = 0; i < header.Length; i++)
            {
                headerIndexByName[header[i]] = i;
            }

            var type = typeof(T);
            var properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance);

            var mappedProperties = new List<(PropertyInfo Property, int ColumnIndex)>();

            foreach (var prop in properties)
            {
                if (prop.GetCustomAttribute<IgnoreAttribute>() != null)
                {
                    continue;
                }

                var columnAttr = prop.GetCustomAttribute<ColumnAttribute>();
                if (columnAttr == null)
                {
                    continue;
                }

                if (!headerIndexByName.TryGetValue(columnAttr.Name, out var index))
                {
                    throw new InvalidOperationException(
                        $"У файлі немає колонки '{columnAttr.Name}' для властивості '{prop.Name}'.");
                }

                mappedProperties.Add((prop, index));
            }

            var result = new List<T>();

            for (var i = 1; i < lines.Length; i++)
            {
                var line = lines[i];
                if (string.IsNullOrWhiteSpace(line)) continue;

                var cells = SplitCsvLine(line);
                var item = new T();

                foreach (var (property, columnIndex) in mappedProperties)
                {
                    string? rawValue = columnIndex < cells.Length ? cells[columnIndex] : null;
                    object? convertedValue = ConvertStringToPropertyType(rawValue, property.PropertyType);
                    property.SetValue(item, convertedValue);
                }

                result.Add(item);
            }

            return result;
        }

        private static string[] SplitCsvLine(string line)
        {
            return line.Split(',', StringSplitOptions.None)
                       .Select(s => s.Trim())
                       .ToArray();
        }

        private static object? ConvertStringToPropertyType(string? rawValue, Type targetType)
        {
            if (string.IsNullOrWhiteSpace(rawValue))
            {
                if (targetType.IsValueType && Nullable.GetUnderlyingType(targetType) == null)
                {
                    return Activator.CreateInstance(targetType);
                }

                return null;
            }

            var underlyingType = Nullable.GetUnderlyingType(targetType) ?? targetType;

            if (underlyingType == typeof(string))
            {
                return rawValue;
            }

            if (underlyingType == typeof(int))
            {
                return int.TryParse(rawValue, out var value) ? value : 0;
            }

            if (underlyingType == typeof(decimal))
            {
                return decimal.TryParse(rawValue, out var value) ? value : 0m;
            }

            if (underlyingType == typeof(bool))
            {
                return bool.TryParse(rawValue, out var value) && value;
            }

            if (underlyingType == typeof(double))
            {
                return double.TryParse(rawValue, out var value) ? value : 0d;
            }

            try
            {
                return Convert.ChangeType(rawValue, underlyingType);
            }
            catch
            {
                return null;
            }
        }
    }
}
