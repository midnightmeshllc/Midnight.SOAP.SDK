using Serilog;
using System.Globalization;
using System.Reflection;
using System.Text;

namespace Midnight.SOAP.SDK.Utilities;

/// <summary>
/// Provides utility methods for parsing CSV formatted strings into strongly-typed objects.
/// </summary>
/// <remarks>This class contains static methods for working with CSV data returned from the Midnight SOAP API.
/// Fields may be wrapped in double quotes, which can contain embedded commas and escaped quotes ("") per standard
/// CSV formatting rules. The first line of the CSV data is expected to contain header names which are matched
/// (case-insensitively) to properties on the target type.</remarks>
public class CsvParsing
{
    /// <summary>
    /// Parses a CSV formatted string into a list of strongly-typed objects.
    /// </summary>
    /// <typeparam name="T">The type of object to create for each CSV data row. Must have a parameterless constructor.</typeparam>
    /// <param name="csv">The CSV string to parse. The first line is expected to be the header row.</param>
    /// <returns>A list of <typeparamref name="T"/> populated from the CSV data. Returns an empty list if the input is null,
    /// empty, or contains only a header row.</returns>
    public static List<T> ParseCsvToList<T>(string csv) where T : new()
    {
        var result = new List<T>();

        if (string.IsNullOrWhiteSpace(csv))
        {
            return result;
        }

        var lines = csv.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);

        if (lines.Length <= 1)
        {
            return result;
        }

        var headers = ParseCsvLine(lines[0]).Select(h => h.Trim()).ToArray();
        var properties = typeof(T).GetProperties();

        for (int i = 1; i < lines.Length; i++)
        {
            var fields = ParseCsvLine(lines[i]);
            var item = new T();

            for (int j = 0; j < headers.Length && j < fields.Count; j++)
            {
                var property = properties.FirstOrDefault(p => string.Equals(p.Name, headers[j], StringComparison.OrdinalIgnoreCase));

                if (property == null || !property.CanWrite)
                {
                    continue;
                }

                SetPropertyValue(item!, property, fields[j]);
            }

            result.Add(item);
        }

        return result;
    }

    /// <summary>
    /// Splits a single CSV line into its individual fields, honoring double-quoted fields that may contain
    /// embedded commas and escaped double quotes ("").
    /// </summary>
    /// <param name="line">The CSV line to parse.</param>
    /// <returns>A list of field values with surrounding quotes removed.</returns>
    private static List<string> ParseCsvLine(string line)
    {
        var fields = new List<string>();
        var sb = new StringBuilder();
        bool inQuotes = false;

        for (int i = 0; i < line.Length; i++)
        {
            char c = line[i];

            if (inQuotes)
            {
                if (c == '"')
                {
                    if (i + 1 < line.Length && line[i + 1] == '"')
                    {
                        sb.Append('"');
                        i++;
                    }
                    else
                    {
                        inQuotes = false;
                    }
                }
                else
                {
                    sb.Append(c);
                }
            }
            else
            {
                if (c == '"')
                {
                    inQuotes = true;
                }
                else if (c == ',')
                {
                    fields.Add(sb.ToString());
                    sb.Clear();
                }
                else
                {
                    sb.Append(c);
                }
            }
        }

        fields.Add(sb.ToString());

        return fields;
    }

    /// <summary>
    /// Converts a raw CSV field value and assigns it to the specified property on the target object, handling
    /// nullable types and leaving properties untouched when the raw value is empty.
    /// </summary>
    /// <param name="target">The object instance to set the property value on.</param>
    /// <param name="property">The property to set.</param>
    /// <param name="rawValue">The raw CSV field value to convert.</param>
    private static void SetPropertyValue(object target, PropertyInfo property, string rawValue)
    {
        if (string.IsNullOrWhiteSpace(rawValue))
        {
            return;
        }

        var targetType = property.PropertyType;
        var underlyingType = Nullable.GetUnderlyingType(targetType) ?? targetType;

        try
        {
            object convertedValue;

            if (underlyingType == typeof(string))
            {
                convertedValue = rawValue;
            }
            else if (underlyingType.IsEnum)
            {
                convertedValue = Enum.Parse(underlyingType, rawValue, ignoreCase: true);
            }
            else
            {
                convertedValue = Convert.ChangeType(rawValue, underlyingType, CultureInfo.InvariantCulture);
            }

            property.SetValue(target, convertedValue);
        }
        catch (Exception ex)
        {
            Log.Warning("Failed to parse CSV field '{Property}' with value '{Value}' to type {Type}: {Message}",
                property.Name, rawValue, targetType, ex.Message);
        }
    }
}
