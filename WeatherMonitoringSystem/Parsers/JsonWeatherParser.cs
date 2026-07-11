
using System.Text.Json;
using WeatherMonitoringSystem.Models;

namespace WeatherMonitoringSystem.Parsers
{
    public class JsonWeatherParser : IWeatherParser
    {
        private readonly JsonSerializerOptions _serializerOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public bool CanParse(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return false;
            }

            return input.TrimStart().StartsWith('{');
        }
        public WeatherData Parse(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                throw new ArgumentException(
                    "Weather data cannot be empty.",
                    nameof(input));
            }

            try
            {
                WeatherData? weatherData =
                    JsonSerializer.Deserialize<WeatherData>(
                        input,
                        _serializerOptions);

                if (weatherData is null)
                {
                    throw new FormatException(
                        "JSON weather data could not be converted.");
                }

                if (string.IsNullOrWhiteSpace(weatherData.Location))
                {
                    throw new FormatException(
                        "JSON weather data must contain a location.");
                }

                return weatherData;
            }
            catch (JsonException exception)
            {
                throw new FormatException(
                    "Weather data contains invalid JSON.",
                    exception);
            }
        }
    }
}
