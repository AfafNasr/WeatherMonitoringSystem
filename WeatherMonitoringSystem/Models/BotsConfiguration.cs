

namespace WeatherMonitoringSystem.Models
{
    public class BotsConfiguration
    {
        public RainBotSettings RainBot { get; set; } = new();

        public SunBotSettings SunBot { get; set; } = new();

        public SnowBotSettings SnowBot { get; set; } = new();
    }
}
