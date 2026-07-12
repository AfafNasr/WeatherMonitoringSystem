using WeatherMonitoringSystem.Bots;
using WeatherMonitoringSystem.Models;
using WeatherMonitoringSystem.Observers;
using WeatherMonitoringSystem.Parsers;
using WeatherMonitoringSystem.Services;

try
{
    // 1. Load bots configuration

    string configurationPath = Path.Combine(
        AppContext.BaseDirectory,
        "botsettings.json");

    var configurationLoader = new ConfigurationLoader();

    BotsConfiguration configuration =
        configurationLoader.Load(configurationPath);

    // 2. Create parser strategies

    var parsers = new List<IWeatherParser>
    {
        new JsonWeatherParser(),
        new XmlWeatherParser()
    };

    var parserService =
        new WeatherParserService(parsers);

    // 3. Create the weather station

    var weatherStation = new WeatherStation();

    // 4. Create bots using their configuration

    IWeatherObserver rainBot =
        new RainBot(configuration.RainBot);

    IWeatherObserver sunBot =
        new SunBot(configuration.SunBot);

    IWeatherObserver snowBot =
        new SnowBot(configuration.SnowBot);

    // 5. Subscribe bots to the weather station

    weatherStation.Subscribe(rainBot);
    weatherStation.Subscribe(sunBot);
    weatherStation.Subscribe(snowBot);

    Console.WriteLine("Weather monitoring system started.");
    Console.WriteLine("Enter weather data or type 'exit' to stop.");

    // 6. Receive multiple weather updates

    while (true)
    {
        Console.WriteLine();
        Console.Write("Enter weather data: ");

        string? input = Console.ReadLine();

        if (string.Equals(
                input,
                "exit",
                StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("Weather monitoring system stopped.");
            break;
        }

        try
        {
            // 7. Convert the raw input into WeatherData

            WeatherData weatherData =
                parserService.Parse(input ?? string.Empty);

            Console.WriteLine();
            Console.WriteLine(
                $"Weather update received for " +
                $"{weatherData.Location}.");

            // 8. Notify all subscribed bots

            weatherStation.Publish(weatherData);
        }
        catch (Exception exception)
        {
            Console.WriteLine($"Error: {exception.Message}");
        }
    }
}
catch (Exception exception)
{
    Console.WriteLine(
        $"Application could not start: {exception.Message}");
}