using System.Text.Json;
using Core.Models;

public static class ConfigLoader
{
    public static SimulationConfig Load(string path)
    {
        if (!File.Exists(path))
        {
            Console.WriteLine($"⚠️ Config file not found: {path}. Using default settings.");
            return new SimulationConfig
            {
                MulticastIp = "239.0.0.1",
                Port = 5005,
                Transmitters = new List<TransmitterConfig>
                {
                    new() { Name = "GPS", IntervalMs = 1000, Label = 175 }
                },
                Receivers = new List<ReceiverConfig>
                {
                    new() { Name = "FlightControl", FilterLabel = 175 }
                }
            };
        }

        try
        {
            var json = File.ReadAllText(path);
            var config = JsonSerializer.Deserialize<SimulationConfig>(
                json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            );

            Validate(config);
            return config!;
        }
        catch (JsonException ex)
        {
            Console.WriteLine($"❌ Invalid JSON format: {ex.Message}");
            Environment.Exit(1);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Error loading config: {ex.Message}");
            Environment.Exit(1);
        }

        return null!; // unreachable
    }

    private static void Validate(SimulationConfig? config)
    {
        if (config == null)
            throw new Exception("Config is null.");

        if (string.IsNullOrWhiteSpace(config.MulticastIp))
            throw new Exception("MulticastIp is missing.");

        if (config.Port <= 0 || config.Port > 65535)
            throw new Exception("Port must be between 1 and 65535.");

        if (config.Transmitters.Count == 0)
            throw new Exception("No transmitters defined.");

        if (config.Receivers.Count == 0)
            throw new Exception("No receivers defined.");
    }
}
