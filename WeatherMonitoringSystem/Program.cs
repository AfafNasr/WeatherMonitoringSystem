using WeatherMonitoringSystem.Models;
using WeatherMonitoringSystem.Parsers;
using WeatherMonitoringSystem.Services;

var parsers = new List<IWeatherParser>
{
    new JsonWeatherParser(),
    new XmlWeatherParser()
};

var weatherParserService =
    new WeatherParserService(parsers);

Console.WriteLine("Enter weather data:");

string input = Console.ReadLine() ?? string.Empty;

try
{
    WeatherData weatherData =
        weatherParserService.Parse(input);

    Console.WriteLine();
    Console.WriteLine("Weather data parsed successfully.");
    Console.WriteLine($"Location: {weatherData.Location}");
    Console.WriteLine($"Temperature: {weatherData.Temperature}");
    Console.WriteLine($"Humidity: {weatherData.Humidity}");
}
catch (Exception exception)
{
    Console.WriteLine();
    Console.WriteLine($"Error: {exception.Message}");
}