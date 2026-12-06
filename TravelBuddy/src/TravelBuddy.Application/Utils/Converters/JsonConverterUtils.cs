using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace TravelBuddy.Utils.Converters
{
    public static class JsonConverterUtils
    {
        public static string GetStringProperty(JsonElement json, string propertyName)
        {
            return json.TryGetProperty(propertyName, out var element) && element.ValueKind == JsonValueKind.String
                ? element.GetString() ?? string.Empty
                : string.Empty;
        }

        public static int GetIntProperty(JsonElement json, string propertyName)
        {
            if (json.TryGetProperty(propertyName, out var element))
            {
                if (element.ValueKind == JsonValueKind.Number && element.TryGetInt32(out var value))
                {
                    return value;
                }
            }
            return 0;
        }

        public static decimal GetDecimalProperty(JsonElement json, string propertyName)
        {
            if (json.TryGetProperty(propertyName, out var element))
            {
                if (element.ValueKind == JsonValueKind.Number && element.TryGetDecimal(out var value))
                {
                    return value;
                }
            }
            return 0m;
        }
    }
}
