using WeatherMonitoringSystem.Bots;
using WeatherMonitoringSystem.Models;

namespace WeatherMoitoringSystemTest.Bots;

public class SnowBotTests
{
    [Fact]
    public void Constructor_ShouldThrowArgumentNullException_WhenSettingsIsNull()
    {
        // Arrange
        RainBotSettings? settings = null;

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() =>
            new RainBot(settings!));
    }

    [Fact]
    public void Update_ShouldThrowArgumentNullException_WhenWeatherDataIsNull()
    {
        // Arrange
        var settings = new SnowBotSettings
        {
            Enabled = true,
            TemperatureThreshold = 0,
            Message = "It is freezing!"
        };

        var bot = new SnowBot(settings);

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() =>
            bot.Update(null!));
    }

    [Fact]
    public void Update_ShouldNotPrintMessage_WhenBotIsDisabled()
    {
        // Arrange
        var settings = new SnowBotSettings
        {
            Enabled = false,
            TemperatureThreshold = 0,
            Message = "It is freezing!"
        };

        var bot = new SnowBot(settings);

        var weatherData = new WeatherData
        {
            Location = "Nablus",
            Temperature = -5,
            Humidity = 60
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
    public void Update_ShouldPrintActivationMessage_WhenTemperatureIsBelowThreshold()
    {
        // Arrange
        var settings = new SnowBotSettings
        {
            Enabled = true,
            TemperatureThreshold = 0,
            Message = "It is freezing!"
        };

        var bot = new SnowBot(settings);

        var weatherData = new WeatherData
        {
            Location = "Nablus",
            Temperature = -5,
            Humidity = 60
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

            Assert.Contains("SnowBot activated!", consoleOutput);
            Assert.Contains(
                "SnowBot: \"It is freezing!\"",
                consoleOutput);
        }
        finally
        {
            Console.SetOut(originalOutput);
        }
    }

    [Fact]
    public void Update_ShouldNotPrintMessage_WhenTemperatureIsAboveThreshold()
    {
        // Arrange
        var settings = new SnowBotSettings
        {
            Enabled = true,
            TemperatureThreshold = 0,
            Message = "It is freezing!"
        };

        var bot = new SnowBot(settings);

        var weatherData = new WeatherData
        {
            Location = "Nablus",
            Temperature = 5,
            Humidity = 60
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
        var settings = new SnowBotSettings
        {
            Enabled = true,
            TemperatureThreshold = 0,
            Message = "It is freezing!"
        };

        var bot = new SnowBot(settings);

        var weatherData = new WeatherData
        {
            Location = "Nablus",
            Temperature = 0,
            Humidity = 60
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
