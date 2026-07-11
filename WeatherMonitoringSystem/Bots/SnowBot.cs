
using WeatherMonitoringSystem.Models;
using WeatherMonitoringSystem.Observers;

namespace WeatherMonitoringSystem.Bots
{
    public class SnowBot : IWeatherObserver
    {
        private readonly SnowBotSettings _settings;
        public SnowBot(SnowBotSettings settings)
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

            if (weatherData.Temperature <_settings.TemperatureThreshold)
            {
                Console.WriteLine("SnowBot activated!");
                Console.WriteLine($"SnowBot: \"{_settings.Message}\"");
            }
        }
    }
    
    }

