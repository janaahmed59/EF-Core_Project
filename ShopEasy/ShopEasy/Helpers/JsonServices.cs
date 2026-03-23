using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
namespace ShopEasy.Helpers
{
    public class JsonServices
    {
        private static readonly JsonSerializerOptions _defaultOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
        };

        // C#
        public static List<T> LoadData<T>(string path)
        {
            try
            {
                var json = File.ReadAllText(path);
                return JsonSerializer.Deserialize<List<T>>(json, _defaultOptions) ?? new List<T>();
            }
            catch (JsonException jex)
            {
                throw new JsonException($"Failed to parse JSON file '{path}': {jex.Message}", jex);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }
    }
}
