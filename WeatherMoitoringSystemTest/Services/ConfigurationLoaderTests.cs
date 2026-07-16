using WeatherMonitoringSystem.Models;
using WeatherMonitoringSystem.Services;
using Xunit;

namespace WeatherMoitoringSystemTest.Services;

public class ConfigurationLoaderTests
{
    [Fact]
    public void Load_ShouldThrowArgumentException_WhenFilePathIsNullOrWhiteSpace()
    {
        // Arrange
        var loader = new ConfigurationLoader();

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            loader.Load(string.Empty));
    }

    [Fact]
    public void Load_ShouldThrowFileNotFoundException_WhenConfigurationFileDoesNotExist()
    {
        // Arrange
        var loader = new ConfigurationLoader();
        string filePath = "NonExistingFile.json";

        // Act & Assert
        Assert.Throws<FileNotFoundException>(() =>
            loader.Load(filePath));
    }

    [Fact]
    public void Load_ShouldThrowInvalidOperationException_WhenConfigurationFileIsEmpty()
    {
        // Arrange
        var loader = new ConfigurationLoader();

        string filePath = Path.GetTempFileName();

        File.WriteAllText(filePath, string.Empty);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() =>
            loader.Load(filePath));

    }

    [Fact]
    public void Load_ShouldReturnBotsConfiguration_WhenJsonIsValid()
    {
        // Arrange
        var loader = new ConfigurationLoader();

        string filePath = Path.GetTempFileName();

        string json =
        """
    {
      "RainBot": {
        "Enabled": true,
        "HumidityThreshold": 70,
        "Message": "Rain"
      },
      "SunBot": {
        "Enabled": true,
        "TemperatureThreshold": 30,
        "Message": "Sun"
      },
      "SnowBot": {
        "Enabled": false,
        "TemperatureThreshold": 0,
        "Message": "Snow"
      }
    }
    """;

        File.WriteAllText(filePath, json);

        // Act
        BotsConfiguration configuration =
        loader.Load(filePath);

        // Assert
        Assert.NotNull(configuration);

        Assert.True(configuration.RainBot.Enabled);
        Assert.Equal(70, configuration.RainBot.HumidityThreshold);
        Assert.Equal("Rain", configuration.RainBot.Message);
       
    }

    [Fact]
    public void Load_ShouldThrowInvalidOperationException_WhenJsonIsInvalid()
    {
        // Arrange
        var loader = new ConfigurationLoader();

        string filePath = Path.GetTempFileName();

        File.WriteAllText(filePath, "{ \"RainBot\": ");

        
         // Act & Assert
        Assert.Throws<InvalidOperationException>(() =>
                loader.Load(filePath));
    }

    [Fact]
    public void Load_ShouldThrowInvalidOperationException_WhenRainBotSectionIsMissing()
    {
        // Arrange
        var loader = new ConfigurationLoader();

        string filePath = Path.GetTempFileName();

        string json =
        """
    {
      "SunBot": {
        "Enabled": true,
        "TemperatureThreshold": 30,
        "Message": "Sun"
      },
      "SnowBot": {
        "Enabled": true,
        "TemperatureThreshold": 0,
        "Message": "Snow"
      }
    }
    """;

        File.WriteAllText(filePath, json);

         // Act & Assert
         Assert.Throws<InvalidOperationException>(() =>
              loader.Load(filePath));
         
    }

    [Fact]
    public void Load_ShouldThrowInvalidOperationException_WhenSunBotSectionIsMissing()
    {
        // Arrange
        var loader = new ConfigurationLoader();

        string filePath = Path.GetTempFileName();

        string json =
        """
    {
      "RainBot": {
        "Enabled": true,
        "HumidityThreshold": 70,
        "Message": "Rain"
      },
      "SnowBot": {
        "Enabled": true,
        "TemperatureThreshold": 0,
        "Message": "Snow"
      }
    }
    """;

        File.WriteAllText(filePath, json);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() =>
             loader.Load(filePath));
    }

    [Fact]
    public void Load_ShouldThrowInvalidOperationException_WhenSnowBotSectionIsMissing()
    {
        // Arrange
        var loader = new ConfigurationLoader();

        string filePath = Path.GetTempFileName();

        string json =
        """
    {
      "RainBot": {
        "Enabled": true,
        "HumidityThreshold": 70,
        "Message": "Rain"
      },
      "SunBot": {
        "Enabled": true,
        "TemperatureThreshold": 30,
        "Message": "Sun"
      }
    }
    """;

        File.WriteAllText(filePath, json);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() =>
              loader.Load(filePath));
    }

    [Fact]
    public void Load_ShouldReturnBotsConfiguration_WhenConfigurationFileIsValid()
    {
        // Arrange
        var loader = new ConfigurationLoader();
        string filePath = Path.GetTempFileName();

        string json =
        """
    {
      "RainBot": {
        "Enabled": true,
        "HumidityThreshold": 70,
        "Message": "Rain message"
      },
      "SunBot": {
        "Enabled": true,
        "TemperatureThreshold": 30,
        "Message": "Sun message"
      },
      "SnowBot": {
        "Enabled": false,
        "TemperatureThreshold": 0,
        "Message": "Snow message"
      }
    }
    """;

        File.WriteAllText(filePath, json);

       
         // Act
         BotsConfiguration result = loader.Load(filePath);

         // Assert
         Assert.NotNull(result);

         Assert.True(result.RainBot!.Enabled);
         Assert.Equal(70, result.RainBot.HumidityThreshold);
         Assert.Equal("Rain message", result.RainBot.Message);

         Assert.True(result.SunBot!.Enabled);
         Assert.Equal(30, result.SunBot.TemperatureThreshold);
         Assert.Equal("Sun message", result.SunBot.Message);

         Assert.False(result.SnowBot!.Enabled);
         Assert.Equal(0, result.SnowBot.TemperatureThreshold);
         Assert.Equal("Snow message", result.SnowBot.Message);
        
    }

    [Fact]
    public void Load_ShouldThrowInvalidOperationException_WhenJsonValueIsNull()
    {
        // Arrange
        var loader = new ConfigurationLoader();
        string filePath = Path.GetTempFileName();

        File.WriteAllText(filePath, "null");

        
         // Act & Assert
         Assert.Throws<InvalidOperationException>(() =>
              loader.Load(filePath));
        
    }
}
