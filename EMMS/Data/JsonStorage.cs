using System.Text.Json;
using System.Text.Json.Serialization;

namespace EMMS
{
    public static class JsonStorage
    {
        private static readonly JsonSerializerOptions Options = new JsonSerializerOptions
        {
            WriteIndented = true,
            Converters = { new JsonStringEnumConverter() }
        };

        public static string DataFolder => Path.Combine(AppContext.BaseDirectory, "DataFiles");

        public static List<T>? Load<T>(string fileName)
        {
            Directory.CreateDirectory(DataFolder);
            string path = Path.Combine(DataFolder, fileName);

            if (!File.Exists(path))
                return null;

            try
            {
                List<T>? items = JsonSerializer.Deserialize<List<T>>(File.ReadAllText(path), Options);
                return items ?? throw new InvalidDataException("The file is empty.");
            }
            catch (JsonException exception)
            {
                throw new InvalidDataException(
                    $"The file '{fileName}' is corrupted and could not be read. ({exception.Message})",
                    exception);
            }
        }

        public static void Save<T>(string fileName, List<T> items)
        {
            Directory.CreateDirectory(DataFolder);
            string path = Path.Combine(DataFolder, fileName);
            string temporaryPath = path + ".tmp";

            File.WriteAllText(temporaryPath, JsonSerializer.Serialize(items, Options));

            if (File.Exists(path))
                File.Replace(temporaryPath, path, null);
            else
                File.Move(temporaryPath, path);
        }
    }
}
