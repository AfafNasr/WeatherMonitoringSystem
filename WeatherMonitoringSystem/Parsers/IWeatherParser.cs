
using WeatherMonitoringSystem.Models;

namespace WeatherMonitoringSystem.Parsers
{
    public interface IWeatherParser
    {
        bool CanParse(string input);

        WeatherData Parse(string input);
    }
}
