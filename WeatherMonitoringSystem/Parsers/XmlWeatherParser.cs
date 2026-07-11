using System.Globalization;
using System.Xml.Linq;
using WeatherMonitoringSystem.Models;

namespace WeatherMonitoringSystem.Parsers
{
    public class XmlWeatherParser : IWeatherParser
    {
        public bool CanParse(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return false;
            }

            return input.TrimStart().StartsWith('<');
        }

        public WeatherData Parse(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                throw new ArgumentException(
                    "Weather data cannot be empty.",
                    nameof(input));
            }

            try
            {
                XDocument document = XDocument.Parse(input);

                XElement root = document.Root
                    ?? throw new FormatException(
                        "XML weather data does not have a root element.");

                string location =
                    GetRequiredElementValue(root, "Location");

                string temperatureValue =
                    GetRequiredElementValue(root, "Temperature");

                string humidityValue =
                    GetRequiredElementValue(root, "Humidity");

                if (!double.TryParse(
                        temperatureValue,
                        NumberStyles.Float,
                        CultureInfo.InvariantCulture,
                        out double temperature))
                {
                    throw new FormatException(
                        "Temperature must be a valid number.");
                }

                if (!double.TryParse(
                        humidityValue,
                        NumberStyles.Float,
                        CultureInfo.InvariantCulture,
                        out double humidity))
                {
                    throw new FormatException(
                        "Humidity must be a valid number.");
                }

                return new WeatherData
                {
                    Location = location,
                    Temperature = temperature,
                    Humidity = humidity
                };
            }
            catch (System.Xml.XmlException exception)
            {
                throw new FormatException(
                    "Weather data contains invalid XML.",
                    exception);
            }
        }

        private static string GetRequiredElementValue(
            XElement root,
            string elementName)
        {
            XElement? element = root.Element(elementName);

            if (element is null ||
                string.IsNullOrWhiteSpace(element.Value))
            {
                throw new FormatException(
                    $"XML weather data must contain {elementName}.");
            }

            return element.Value;
        }
    }
}
