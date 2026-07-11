
using WeatherMonitoringSystem.Models;
using WeatherMonitoringSystem.Parsers;

namespace WeatherMonitoringSystem.Services
{
    public class WeatherParserService
    {
        private readonly IEnumerable<IWeatherParser> _parsers;

        public WeatherParserService(
            IEnumerable<IWeatherParser> parsers)
        {
            _parsers = parsers
                ?? throw new ArgumentNullException(nameof(parsers));
        }

        public WeatherData Parse(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                throw new ArgumentException(
                    "Weather data cannot be empty.",
                    nameof(input));
            }

            IWeatherParser? parser =
                _parsers.FirstOrDefault(
                    parser => parser.CanParse(input));

            if (parser is null)
            {
                throw new NotSupportedException(
                    "The provided weather data format is not supported.");
            }

            return parser.Parse(input);
        }

    }
}
