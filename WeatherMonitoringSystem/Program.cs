using WeatherMonitoringSystem.Models;
using WeatherMonitoringSystem.Services;

try
{
    var configurationLoader = new ConfigurationLoader();

    string configurationPath =
        Path.Combine(AppContext.BaseDirectory, "botsettings.json");

    BotsConfiguration configuration =
        configurationLoader.Load(configurationPath);

    Console.WriteLine("Configuration loaded successfully.");
    Console.WriteLine();

    Console.WriteLine($"RainBot enabled: {configuration.RainBot.Enabled}");
    Console.WriteLine(
        $"RainBot humidity threshold: " +
        $"{configuration.RainBot.HumidityThreshold}");
    Console.WriteLine($"RainBot message: {configuration.RainBot.Message}");

    Console.WriteLine();

    Console.WriteLine($"SunBot enabled: {configuration.SunBot.Enabled}");
    Console.WriteLine(
        $"SunBot temperature threshold: " +
        $"{configuration.SunBot.TemperatureThreshold}");
    Console.WriteLine($"SunBot message: {configuration.SunBot.Message}");

    Console.WriteLine();

    Console.WriteLine($"SnowBot enabled: {configuration.SnowBot.Enabled}");
    Console.WriteLine(
        $"SnowBot temperature threshold: " +
        $"{configuration.SnowBot.TemperatureThreshold}");
    Console.WriteLine($"SnowBot message: {configuration.SnowBot.Message}");
}
catch (Exception exception)
{
    Console.WriteLine($"Error: {exception.Message}");
}