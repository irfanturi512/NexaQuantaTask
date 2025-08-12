
using System.Collections.Generic;
using System.Linq;
using MicroServices.Models.Users;
using DAL.ViewModel;

using System;
using System.Security.Cryptography;
using System.Text;
using ReactCrudDemo.Models;
using ReactCrudDemo.Authorization;
using ReactCrudDemo.ViewModel;
using ReactCrudDemo.Models.Users;
using System.Globalization;
using System.IO;
using System.Reflection;
using Newtonsoft.Json.Linq;

namespace ReactCrudDemo.Services
{
    public interface ICSVParserService
    {
        List<T> ParseCsv<T>(string filePath) where T : new();
    }

    public  class CsvParserService : ICSVParserService
    {
        public  List<T> ParseCsv<T>(string filePath) where T : new()
        {
            var result = new List<T>();
            var propertyMap = new Dictionary<string, PropertyInfo>(StringComparer.OrdinalIgnoreCase);

            using (var reader = new StreamReader(filePath))
            {
                string headerLine = reader.ReadLine();
                if (string.IsNullOrWhiteSpace(headerLine))
                    throw new InvalidOperationException("CSV file is missing a header line.");

                string[] headers = headerLine.Split(',')
    .Select(h => h.Trim('\uFEFF', ' ', '"', '/')) // Remove BOM, spaces, quotes, slashes
    .ToArray();


                // Build a case-insensitive map of headers to properties
                var properties = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
                foreach (var prop in properties)
                {
                    propertyMap[prop.Name] = prop;
                }

                int lineNumber = 1;
                while (!reader.EndOfStream)
                {
                    string line = reader.ReadLine();
                    lineNumber++;
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    string[] values = line.Split(',')
    .Select(h => h.Trim('\uFEFF', ' ', '"', '/')) // Remove BOM, spaces, quotes, slashes
    .ToArray();
                    if(!values.All(string.IsNullOrWhiteSpace))
                    {
                    if (values.Length != headers.Length)
                    {
                        Console.WriteLine($"Line {lineNumber} skipped: column count mismatch.");
                        continue;
                    }

                    try
                    {
                        T obj = new T();

                        for (int i = 0; i < headers.Length; i++)
                        {
                            string header = headers[i].Trim();
                            string value = values[i].Trim();

                            if (propertyMap.TryGetValue(header, out var property))
                            {
                                object convertedValue = ConvertValue(value, property.PropertyType);
                                property.SetValue(obj, convertedValue);
                            }
                        }

                        result.Add(obj);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error parsing line {lineNumber}: {ex.Message}");
                    }

                    }
                }
            }

            return result;
        }

        private static object ConvertValue(string value, Type type)
        {
            if (string.IsNullOrEmpty(value))
            {
                return type.IsValueType ? Activator.CreateInstance(type) : null;
            }

            if (type == typeof(string))
                return value;

            if (type.IsEnum)
                return Enum.Parse(type, value, ignoreCase: true);

            return Convert.ChangeType(value, type, CultureInfo.InvariantCulture);
        }
    }

}
