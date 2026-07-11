
using WeatherMonitoringSystem.Models;

namespace WeatherMonitoringSystem.Observers
{
    public interface IWeatherObserver
    {
        void Update(WeatherData weatherData);
    }
}
