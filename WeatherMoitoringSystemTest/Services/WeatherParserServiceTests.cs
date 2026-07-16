using Moq;
using WeatherMonitoringSystem.Models;
using WeatherMonitoringSystem.Parsers;
using WeatherMonitoringSystem.Services;

namespace WeatherMoitoringSystemTest.Services;

public class WeatherParserServiceTests
{
    [Fact]
    public void Constructor_ShouldThrowArgumentNullException_WhenParsersIsNull()
    {
        // Arrange
        IEnumerable<IWeatherParser>? parsers = null;

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() =>
            new WeatherParserService(parsers!));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Parse_ShouldThrowArgumentException_WhenInputIsNullOrWhiteSpace(string? input)
    {
        // Arrange
        var parsers = Array.Empty<IWeatherParser>();

        var service =
            new WeatherParserService(parsers);

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            service.Parse(input!));
    }

    [Fact]
    public void Parse_ShouldReturnWeatherData_WhenMatchingParserExists()
    {
        // Arrange
        string input =
            """{"Location":"Nablus","Temperature":30,"Humidity":60}""";

        var expectedWeatherData = new WeatherData
        {
            Location = "Nablus",
            Temperature = 30,
            Humidity = 60
        };

        var parserMock = new Mock<IWeatherParser>();

        parserMock
            .Setup(parser => parser.CanParse(input))
            .Returns(true);

        parserMock
            .Setup(parser => parser.Parse(input))
            .Returns(expectedWeatherData);

        var service = new WeatherParserService(
            new[] { parserMock.Object });

        // Act
        WeatherData result = service.Parse(input);

        // Assert
        Assert.Same(expectedWeatherData, result);

        parserMock.Verify(
            parser => parser.CanParse(input),
            Times.Once);

        parserMock.Verify(
            parser => parser.Parse(input),
            Times.Once);
    }

    [Fact]
    public void Parse_ShouldThrowNotSupportedException_WhenNoParserCanParseInput()
    {
        // Arrange
        string input = "Unsupported Weather Data";

        var parserMock = new Mock<IWeatherParser>();

        parserMock
            .Setup(parser => parser.CanParse(input))
            .Returns(false);

        var service = new WeatherParserService(
            new[] { parserMock.Object });

        // Act & Assert
        Assert.Throws<NotSupportedException>(() =>
            service.Parse(input));

        parserMock.Verify(
            parser => parser.CanParse(input),
            Times.Once);

        parserMock.Verify(
            parser => parser.Parse(It.IsAny<string>()),
            Times.Never);
    }


}
