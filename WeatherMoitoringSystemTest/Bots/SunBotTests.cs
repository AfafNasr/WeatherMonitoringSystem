using WeatherMonitoringSystem.Bots;
using WeatherMonitoringSystem.Models;
using WeatherMonitoringSystem.Observers;

namespace WeatherMoitoringSystemTest.Bots;

public class SunBotTests
{
    [Fact]
    public void Constructor_ShouldThrowArgumentNullException_WhenSettingsIsNull()
    {
        // Arrange
        SunBotSettings? settings = null;

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() =>
            new SunBot(settings!));
    }

    [Fact]
    public void Update_ShouldThrowArgumentNullException_WhenWeatherDataIsNull()
    {
        // Arrange
        var settings = new SunBotSettings
        {
            Enabled = true,
            TemperatureThreshold = 30,
            Message = "It is very hot!"
        };

        var bot = new SunBot(settings);

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() =>
            bot.Update(null!));
    }

    [Fact]
    public void Update_ShouldNotPrintMessage_WhenBotIsDisabled()
    {
        // Arrange
        var settings = new SunBotSettings
        {
            Enabled = false,
            TemperatureThreshold = 30,
            Message = "It is very hot!"
        };

        var bot = new SunBot(settings);

        var weatherData = new WeatherData
        {
            Location = "Nablus",
            Temperature = 40,
            Humidity = 50
        };

        using var output = new StringWriter();
        TextWriter originalOutput = Console.Out;

        try
        {
            Console.SetOut(output);

            // Act
            bot.Update(weatherData);

            // Assert
            Assert.Equal(string.Empty, output.ToString());
        }
        finally
        {
            Console.SetOut(originalOutput);
        }
    }

    [Fact]
    public void Update_ShouldPrintActivationMessage_WhenTemperatureExceedsThreshold()
    {
        // Arrange
        var settings = new SunBotSettings
        {
            Enabled = true,
            TemperatureThreshold = 30,
            Message = "It is very hot!"
        };

        var bot = new SunBot(settings);

        var weatherData = new WeatherData
        {
            Location = "Nablus",
            Temperature = 35,
            Humidity = 50
        };

        using var output = new StringWriter();
        TextWriter originalOutput = Console.Out;

        try
        {
            Console.SetOut(output);

            // Act
            bot.Update(weatherData);

            // Assert
            string consoleOutput = output.ToString();

            Assert.Contains("SunBot activated!", consoleOutput);
            Assert.Contains(
                "SunBot: \"It is very hot!\"",
                consoleOutput);
        }
        finally
        {
            Console.SetOut(originalOutput);
        }
    }

    [Fact]
    public void Update_ShouldNotPrintMessage_WhenTemperatureIsBelowThreshold()
    {
        // Arrange
        var settings = new SunBotSettings
        {
            Enabled = true,
            TemperatureThreshold = 30,
            Message = "It is very hot!"
        };

        var bot = new SunBot(settings);

        var weatherData = new WeatherData
        {
            Location = "Nablus",
            Temperature = 25,
            Humidity = 50
        };

        using var output = new StringWriter();
        TextWriter originalOutput = Console.Out;

        try
        {
            Console.SetOut(output);

            // Act
            bot.Update(weatherData);

            // Assert
            Assert.Equal(string.Empty, output.ToString());
        }
        finally
        {
            Console.SetOut(originalOutput);
        }
    }

    [Fact]
    public void Update_ShouldNotPrintMessage_WhenTemperatureEqualsThreshold()
    {
        // Arrange
        var settings = new SunBotSettings
        {
            Enabled = true,
            TemperatureThreshold = 30,
            Message = "It is very hot!"
        };

        var bot = new SunBot(settings);

        var weatherData = new WeatherData
        {
            Location = "Nablus",
            Temperature = 30,
            Humidity = 50
        };

        using var output = new StringWriter();
        TextWriter originalOutput = Console.Out;

        try
        {
            Console.SetOut(output);

            // Act
            bot.Update(weatherData);

            // Assert
            Assert.Equal(string.Empty, output.ToString());
        }
        finally
        {
            Console.SetOut(originalOutput);
        }
    }
}
