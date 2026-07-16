using WeatherMonitoringSystem.Parsers;
using System.Xml;
using WeatherMonitoringSystem.Models;

namespace WeatherMoitoringSystemTest.Parsers;

public class XmlWeatherParserTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void CanParse_ShouldReturnFalse_WhenInputIsNullOrWhiteSpace(string? input)
    {
        // Arrange
        var parser = new XmlWeatherParser();

        // Act
        bool result = parser.CanParse(input!);

        // Assert
        Assert.False(result);
    }

    [Theory]
    [InlineData("<WeatherData></WeatherData>")]
    [InlineData("   <WeatherData></WeatherData>")]
    [InlineData("<WeatherData />")]
    public void CanParse_ShouldReturnTrue_WhenInputStartsWithOpeningAngleBracket(string input)
    {
        // Arrange
        var parser = new XmlWeatherParser();

        // Act
        bool result = parser.CanParse(input);

        // Assert
        Assert.True(result);
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("Weather Data")]
    [InlineData("Location,Nablus,30,60")]
    public void CanParse_ShouldReturnFalse_WhenInputDoesNotStartWithOpeningAngleBracket(
        string input)
    {
        // Arrange
        var parser = new XmlWeatherParser();

        // Act
        bool result = parser.CanParse(input);

        // Assert
        Assert.False(result);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Parse_ShouldThrowArgumentException_WhenInputIsNullOrWhiteSpace(
        string? input)
    {
        // Arrange
        var parser = new XmlWeatherParser();

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            parser.Parse(input!));
    }

    [Fact]
    public void Parse_ShouldReturnWeatherData_WhenXmlIsValid()
    {
        // Arrange
        var parser = new XmlWeatherParser();

        string input =
            """
            <WeatherData>
                <Location>Nablus</Location>
                <Temperature>30.5</Temperature>
                <Humidity>60</Humidity>
            </WeatherData>
            """;

        // Act
        WeatherData result = parser.Parse(input);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Nablus", result.Location);
        Assert.Equal(30.5, result.Temperature);
        Assert.Equal(60, result.Humidity);
    }

    [Fact]
    public void Parse_ShouldThrowFormatException_WhenXmlIsInvalid()
    {
        // Arrange
        var parser = new XmlWeatherParser();

        string input =
            """
            <WeatherData>
                <Location>Nablus</Location>
            """;

        // Act
        FormatException exception =
            Assert.Throws<FormatException>(() =>
                parser.Parse(input));

        // Assert
        Assert.IsType<XmlException>(exception.InnerException);
    }

    [Fact]
    public void Parse_ShouldThrowFormatException_WhenLocationElementIsMissing()
    {
        // Arrange
        var parser = new XmlWeatherParser();

        string input =
            """
            <WeatherData>
                <Temperature>30</Temperature>
                <Humidity>60</Humidity>
            </WeatherData>
            """;

        // Act & Assert
        Assert.Throws<FormatException>(() =>
            parser.Parse(input));
    }

    [Fact]
    public void Parse_ShouldThrowFormatException_WhenTemperatureElementIsMissing()
    {
        // Arrange
        var parser = new XmlWeatherParser();

        string input =
            """
            <WeatherData>
                <Location>Nablus</Location>
                <Humidity>60</Humidity>
            </WeatherData>
            """;

        // Act & Assert
        Assert.Throws<FormatException>(() =>
            parser.Parse(input));
    }

    [Fact]
    public void Parse_ShouldThrowFormatException_WhenHumidityElementIsMissing()
    {
        // Arrange
        var parser = new XmlWeatherParser();

        string input =
            """
            <WeatherData>
                <Location>Nablus</Location>
                <Temperature>30</Temperature>
            </WeatherData>
            """;

        // Act & Assert
        Assert.Throws<FormatException>(() =>
            parser.Parse(input));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Parse_ShouldThrowFormatException_WhenLocationIsEmptyOrWhiteSpace(string location)
    {
        // Arrange
        var parser = new XmlWeatherParser();

        string input =
            $"""
            <WeatherData>
                <Location>{location}</Location>
                <Temperature>30</Temperature>
                <Humidity>60</Humidity>
            </WeatherData>
            """;

        // Act & Assert
        Assert.Throws<FormatException>(() =>
            parser.Parse(input));
    }

    [Fact]
    public void Parse_ShouldThrowFormatException_WhenTemperatureIsInvalid()
    {
        // Arrange
        var parser = new XmlWeatherParser();

        string input =
            """
            <WeatherData>
                <Location>Nablus</Location>
                <Temperature>invalid</Temperature>
                <Humidity>60</Humidity>
            </WeatherData>
            """;

        // Act & Assert
        Assert.Throws<FormatException>(() =>
            parser.Parse(input));
    }

    [Fact]
    public void Parse_ShouldThrowFormatException_WhenHumidityIsInvalid()
    {
        // Arrange
        var parser = new XmlWeatherParser();

        string input =
            """
            <WeatherData>
                <Location>Nablus</Location>
                <Temperature>30</Temperature>
                <Humidity>invalid</Humidity>
            </WeatherData>
            """;

        // Act & Assert
        Assert.Throws<FormatException>(() =>
            parser.Parse(input));
    }
}
