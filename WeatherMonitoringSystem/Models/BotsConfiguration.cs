namespace WeatherMonitoringSystem.Models;

public class BotsConfiguration
{
    public RainBotSettings? RainBot { get; set; } 

    public SunBotSettings? SunBot { get; set; } 

    public SnowBotSettings? SnowBot { get; set; } 
}
