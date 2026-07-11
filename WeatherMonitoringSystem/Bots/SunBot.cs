
using WeatherMonitoringSystem.Models;
using WeatherMonitoringSystem.Observers;

namespace WeatherMonitoringSystem.Bots
{
    public class SunBot : IWeatherObserver
    {
        private readonly SunBotSettings _settings;
        public SunBot(SunBotSettings settings)
        {
            _settings = settings
              ?? throw new ArgumentNullException(nameof(settings)); ;
        }
        public void Update(WeatherData weatherData)
        {
            ArgumentNullException.ThrowIfNull(weatherData);

            if (!_settings.Enabled)
            {
                return;
            }

            if (weatherData.Temperature > _settings.TemperatureThreshold)
            {
                Console.WriteLine("SunBot activated!");
                Console.WriteLine($"SunBot: \"{_settings.Message}\"");
            }
        }
        
    }
}
