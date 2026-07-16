using WeatherMonitoringSystem.Bots;
using WeatherMonitoringSystem.Models;

namespace WeatherMoitoringSystemTest.Bots;

public class RainBotTests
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
        var settings = new RainBotSettings
        {
            Enabled = true,
            HumidityThreshold = 70,
            Message = "Rain is coming!"
        };

        var bot = new RainBot(settings);

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() =>
            bot.Update(null!));
    }

    [Fact]
    public void Update_ShouldNotPrintMessage_WhenBotIsDisabled()
    {
        // Arrange
        var settings = new RainBotSettings
        {
            Enabled = false,
            HumidityThreshold = 70,
            Message = "Rain is coming!"
        };

        var bot = new RainBot(settings);

        var weatherData = new WeatherData
        {
            Location = "Nablus",
            Temperature = 25,
            Humidity = 90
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
    public void Update_ShouldPrintActivationMessage_WhenHumidityExceedsThreshold()
    {
        // Arrange
        var settings = new RainBotSettings
        {
            Enabled = true,
            HumidityThreshold = 70,
            Message = "Rain is coming!"
        };

        var bot = new RainBot(settings);

        var weatherData = new WeatherData
        {
            Location = "Nablus",
            Temperature = 25,
            Humidity = 80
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

            Assert.Contains("RainBot activated!", consoleOutput);
            Assert.Contains("RainBot: \"Rain is coming!\"", consoleOutput);
        }
        finally
        {
            Console.SetOut(originalOutput);
        }
    }

    [Fact]
    public void Update_ShouldNotPrintMessage_WhenHumidityIsBelowThreshold()
    {
        // Arrange
        var settings = new RainBotSettings
        {
            Enabled = true,
            HumidityThreshold = 70,
            Message = "Rain is coming!"
        };

        var bot = new RainBot(settings);

        var weatherData = new WeatherData
        {
            Location = "Nablus",
            Temperature = 25,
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
    public void Update_ShouldNotPrintMessage_WhenHumidityEqualsThreshold()
    {
        // Arrange
        var settings = new RainBotSettings
        {
            Enabled = true,
            HumidityThreshold = 70,
            Message = "Rain is coming!"
        };

        var bot = new RainBot(settings);

        var weatherData = new WeatherData
        {
            Location = "Nablus",
            Temperature = 25,
            Humidity = 70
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
