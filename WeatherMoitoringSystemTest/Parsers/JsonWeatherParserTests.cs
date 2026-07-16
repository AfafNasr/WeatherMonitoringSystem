using WeatherMonitoringSystem.Parsers;

namespace WeatherMoitoringSystemTest.Parsers;

public class JsonWeatherParserTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void CanParse_ShouldReturnFalse_WhenInputIsNullOrWhiteSpace(
    string? input)
    {
        // Arrange
        var parser = new JsonWeatherParser();

        // Act
        bool result = parser.CanParse(input!);

        // Assert
        Assert.False(result);
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("{\"Location\":\"Nablus\"}")]
    [InlineData("   {\"Location\":\"Nablus\"}")]
    public void CanParse_ShouldReturnTrue_WhenInputStartsWithOpeningBrace(string input)
    {
        // Arrange
        var parser = new JsonWeatherParser();

        // Act
        bool result = parser.CanParse(input);

        // Assert
        Assert.True(result);
    }

    [Theory]
    [InlineData("<WeatherData></WeatherData>")]
    [InlineData("Location,Nablus,30,60")]
    [InlineData("Unsupported input")]
    public void CanParse_ShouldReturnFalse_WhenInputDoesNotStartWithOpeningBrace(string input)
    {
        // Arrange
        var parser = new JsonWeatherParser();

        // Act
        bool result = parser.CanParse(input);

        // Assert
        Assert.False(result);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Parse_ShouldThrowArgumentException_WhenInputIsNullOrWhiteSpace(string? input)
    {
        // Arrange
        var parser = new JsonWeatherParser();

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            parser.Parse(input!));
    }

    [Fact]
    public void Parse_ShouldReturnWeatherData_WhenJsonIsValid()
    {
        // Arrange
        var parser = new JsonWeatherParser();

        string input =
            """
        {
          "Location": "Nablus",
          "Temperature": 30.5,
          "Humidity": 60
        }
        """;

        // Act
        var result = parser.Parse(input);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Nablus", result.Location);
        Assert.Equal(30.5, result.Temperature);
        Assert.Equal(60, result.Humidity);
    }

    [Fact]
    public void Parse_ShouldDeserializeJson_WhenPropertyNamesUseDifferentCasing()
    {
        // Arrange
        var parser = new JsonWeatherParser();

        string input =
            """
        {
          "location": "Ramallah",
          "temperature": 22,
          "humidity": 55
        }
        """;

        // Act
        var result = parser.Parse(input);

        // Assert
        Assert.Equal("Ramallah", result.Location);
        Assert.Equal(22, result.Temperature);
        Assert.Equal(55, result.Humidity);
    }

    [Fact]
    public void Parse_ShouldThrowFormatException_WhenJsonValueIsNull()
    {
        // Arrange
        var parser = new JsonWeatherParser();

        // Act & Assert
        Assert.Throws<FormatException>(() =>
            parser.Parse("null"));
    }

    [Fact]
    public void Parse_ShouldThrowFormatException_WhenLocationIsMissing()
    {
        // Arrange
        var parser = new JsonWeatherParser();

        string input =
            """
        {
          "Temperature": 30,
          "Humidity": 60
        }
        """;

        // Act & Assert
        Assert.Throws<FormatException>(() =>
            parser.Parse(input));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Parse_ShouldThrowFormatException_WhenLocationIsEmptyOrWhiteSpace(
    string location)
    {
        // Arrange
        var parser = new JsonWeatherParser();

        string input =
            $$"""
        {
          "Location": "{{location}}",
          "Temperature": 30,
          "Humidity": 60
        }
        """;

        // Act & Assert
        Assert.Throws<FormatException>(() =>
            parser.Parse(input));
    }

}
