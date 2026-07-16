# Weather Monitoring System

A C# console application that receives weather data in JSON or XML format, converts it into a unified `WeatherData` object, and notifies configurable weather bots.

## Features

- Supports JSON and XML weather input.
- Automatically selects the suitable parser.
- Converts different input formats into one `WeatherData` model.
- Loads bot settings from `botsettings.json`.
- Supports `RainBot`, `SunBot`, and `SnowBot`.
- Uses the Strategy and Observer design patterns.
- Includes unit tests using xUnit and Moq.
  

## Application Flow

```text
User Input
    ↓
WeatherParserService
    ↓
JsonWeatherParser or XmlWeatherParser
    ↓
WeatherData
    ↓
WeatherStation
    ↓
RainBot / SunBot / SnowBot
```

1. The application loads the bot configuration.
2. The user enters weather data.
3. `WeatherParserService` selects the suitable parser.
4. The parser converts the input into a `WeatherData` object.
5. `WeatherStation` publishes the weather update.
6. Every subscribed bot checks its settings and activation condition.

## Weather Bots

### RainBot

Activates when the bot is enabled and:

```text
Humidity > HumidityThreshold
```

### SunBot

Activates when the bot is enabled and:

```text
Temperature > TemperatureThreshold
```

### SnowBot

Activates when the bot is enabled and:

```text
Temperature < TemperatureThreshold
```

More than one bot may activate for the same weather update.


## Design Patterns

### Strategy Pattern

The Strategy Pattern is used to handle different weather input formats.

- `IWeatherParser` defines the parsing contract.
- `JsonWeatherParser` parses JSON input.
- `XmlWeatherParser` parses XML input.
- `WeatherParserService` selects the matching parser using `CanParse()`.

A new format can be supported by creating another class that implements `IWeatherParser`.

### Observer Pattern

The Observer Pattern is used to notify the bots when new weather data arrives.

- `WeatherStation` is the publisher.
- `IWeatherObserver` defines the observer contract.
- `RainBot`, `SunBot`, and `SnowBot` are observers.

`WeatherStation` sends the update to every subscribed bot, and each bot independently decides whether to activate.

## Project Structure

```text
WeatherMonitoringSystem
├── Bots
├── Models
├── Observers
├── Parsers
├── Services
├── botsettings.json
└── Program.cs
```

## Unit Tests

The project uses:
- xUnit
- Moq
- `StringWriter` for testing console output
