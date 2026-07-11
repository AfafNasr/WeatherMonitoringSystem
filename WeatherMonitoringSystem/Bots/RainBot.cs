
using WeatherMonitoringSystem.Models;
using WeatherMonitoringSystem.Observers;

namespace WeatherMonitoringSystem.Bots
{
    public class RainBot : IWeatherObserver
    {

        private readonly RainBotSettings _settings;

        public RainBot(RainBotSettings settings)
        {
            _settings = settings
                ?? throw new ArgumentNullException(nameof(settings));
        }


        public void Update(WeatherData weatherData)
        {
            ArgumentNullException.ThrowIfNull(weatherData);

            if (!_settings.Enabled)
            {
                return;
            }

            if (weatherData.Humidity > _settings.HumidityThreshold)
            {
                Console.WriteLine("RainBot activated!");
                Console.WriteLine($"RainBot: \"{_settings.Message}\"");
            }
        }
    }
}
