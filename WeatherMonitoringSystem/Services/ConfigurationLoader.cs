
using System.Text.Json;
using WeatherMonitoringSystem.Models;

namespace WeatherMonitoringSystem.Services
{
    public class ConfigurationLoader
    {
        public BotsConfiguration Load(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException(
                    "Configuration file path cannot be empty.",
                    nameof(filePath));
            }

            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException(
                    $"Configuration file was not found: {filePath}",
                    filePath);
            }

            string jsonContent = File.ReadAllText(filePath);

            if (string.IsNullOrWhiteSpace(jsonContent))
            {
                throw new InvalidOperationException(
                    "Configuration file is empty.");
            }

            var serializerOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            BotsConfiguration? configuration;

            try
            {
                configuration =
                    JsonSerializer.Deserialize<BotsConfiguration>(
                        jsonContent,
                        serializerOptions);
            }
            catch (JsonException exception)
            {
                throw new InvalidOperationException(
                    "Configuration file contains invalid JSON.",
                    exception);
            }

            if (configuration is null
                || configuration.RainBot is null
                || configuration.SunBot is null
                || configuration.SnowBot is null)
            {
                throw new InvalidOperationException(
                     "Configuration is missing one or more required bot settings sections.");
            }

            return configuration;
        }

    }
}
