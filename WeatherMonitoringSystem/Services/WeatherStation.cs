
using WeatherMonitoringSystem.Models;
using WeatherMonitoringSystem.Observers;

namespace WeatherMonitoringSystem.Services
{
    public class WeatherStation
    {
        private readonly List<IWeatherObserver> _observers = new();

        public void Subscribe(IWeatherObserver observer)
        {
            ArgumentNullException.ThrowIfNull(observer);

            if (!_observers.Contains(observer))
            {
                _observers.Add(observer);
            }
        }

        public void Unsubscribe(IWeatherObserver observer)
        {
            ArgumentNullException.ThrowIfNull(observer);

            _observers.Remove(observer);
        }

        public void Publish(WeatherData weatherData)
        {
            ArgumentNullException.ThrowIfNull(weatherData);

            foreach (IWeatherObserver observer in _observers.ToArray())
            {
                observer.Update(weatherData);
            }
        }
    }
}
