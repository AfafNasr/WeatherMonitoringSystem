

namespace WeatherMonitoringSystem.Models
{
    public abstract class BotSettings
    {
        public bool Enabled { get; set; }

        public string Message { get; set; } = string.Empty;
    }
}
