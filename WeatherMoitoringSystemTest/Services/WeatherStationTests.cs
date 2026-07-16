using WeatherMonitoringSystem.Models;
using WeatherMonitoringSystem.Observers;
using WeatherMonitoringSystem.Services;
using Moq;

namespace WeatherMoitoringSystemTest.Services;

public class WeatherStationTests
{

    [Fact]
    public void Subscribe_ShouldThrowArgumentNullException_WhenObserverIsNull()
    {
        // Arrange
        var weatherStation = new WeatherStation();

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() =>
            weatherStation.Subscribe(null!));
    }

    [Fact]
    public void Subscribe_ShouldNotifyObserver_WhenWeatherDataIsPublished()
    {
        // Arrange
        var weatherStation = new WeatherStation();

        var observerMock = new Mock<IWeatherObserver>();

        var weatherData = new WeatherData
        {
            Location = "Nablus",
            Temperature = 30,
            Humidity = 60
        };

        weatherStation.Subscribe(observerMock.Object);

        // Act
        weatherStation.Publish(weatherData);

        // Assert
        observerMock.Verify(
            observer => observer.Update(weatherData),
            Times.Once);
    }

    [Fact]
    public void Subscribe_ShouldNotAddObserverTwice_WhenObserverIsAlreadySubscribed()
    {
        // Arrange
        var weatherStation = new WeatherStation();

        var observerMock = new Mock<IWeatherObserver>();

        var weatherData = new WeatherData
        {
            Location = "Nablus",
            Temperature = 30,
            Humidity = 60
        };

        weatherStation.Subscribe(observerMock.Object);

        weatherStation.Subscribe(observerMock.Object);

        // Act
        weatherStation.Publish(weatherData);

        // Assert
        observerMock.Verify(
            observer => observer.Update(weatherData),
            Times.Once);
    }

    [Fact]
    public void Unsubscribe_ShouldThrowArgumentNullException_WhenObserverIsNull()
    {
        // Arrange
        var weatherStation = new WeatherStation();

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() =>
            weatherStation.Unsubscribe(null!));
    }

    [Fact]
    public void Unsubscribe_ShouldNotNotifyObserver_WhenWeatherDataIsPublished()
    {
        // Arrange
        var weatherStation = new WeatherStation();

        var observerMock = new Mock<IWeatherObserver>();

        var weatherData = new WeatherData
        {
            Location = "Nablus",
            Temperature = 30,
            Humidity = 60
        };

        weatherStation.Subscribe(observerMock.Object);
        weatherStation.Unsubscribe(observerMock.Object);

        // Act
        weatherStation.Publish(weatherData);

        // Assert
        observerMock.Verify(
            observer => observer.Update(It.IsAny<WeatherData>()),
            Times.Never);
    }

    [Fact]
    public void Publish_ShouldThrowArgumentNullException_WhenWeatherDataIsNull()
    {
        // Arrange
        var weatherStation = new WeatherStation();

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() =>
            weatherStation.Publish(null!));
    }

    [Fact]
    public void Publish_ShouldNotifyAllSubscribedObservers()
    {
        // Arrange
        var weatherStation = new WeatherStation();

        var observer1 = new Mock<IWeatherObserver>();
        var observer2 = new Mock<IWeatherObserver>();
        var observer3 = new Mock<IWeatherObserver>();

        var weatherData = new WeatherData
        {
            Location = "Nablus",
            Temperature = 30,
            Humidity = 60
        };

        weatherStation.Subscribe(observer1.Object);
        weatherStation.Subscribe(observer2.Object);
        weatherStation.Subscribe(observer3.Object);

        // Act
        weatherStation.Publish(weatherData);

        // Assert
        observer1.Verify(
            observer => observer.Update(weatherData),
            Times.Once);

        observer2.Verify(
            observer => observer.Update(weatherData),
            Times.Once);

        observer3.Verify(
            observer => observer.Update(weatherData),
            Times.Once);
    }

}
