namespace Core.Models
{
    public class SimulationConfig
    {
        public string MulticastIp { get; set; } = "239.0.0.1";
        public int Port { get; set; } = 5005;
        public List<TransmitterConfig> Transmitters { get; set; } = new();
        public List<ReceiverConfig> Receivers { get; set; } = new();
    }

    public class TransmitterConfig
    {
        public string Name { get; set; } = "";
        public int IntervalMs { get; set; }
        public byte Label { get; set; }
    }

    public class ReceiverConfig
    {
        public string Name { get; set; } = "";
        public byte FilterLabel { get; set; }
    }
}
