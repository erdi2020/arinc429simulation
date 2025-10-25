using System.Timers;
using Core.Interfaces;
using Core.Models;
using Infrastructure;

namespace Core.Services
{
    public class ArincTransmitter : IArincDevice
    {
        public string Name { get; }
        private readonly ArincBus _bus;
        private readonly IEncoder _encoder;
        private readonly System.Timers.Timer _timer;
        private readonly Random _random = new();    
        private readonly IUdpSender? _udpSender;
        private readonly SignalRClient? _signalRClient;
        private readonly byte _label;

        public ArincTransmitter(string name, ArincBus bus, IEncoder encoder, double intervalMs, IUdpSender? udpSender,SignalRClient? signalRClient, byte label)
        {
            Name = name;
            _bus = bus;
            _encoder = encoder;
            _udpSender = udpSender;
            _label = label;
            _signalRClient = signalRClient;

            _timer = new System.Timers.Timer(intervalMs);
            _timer.Elapsed += OnTimedEvent;
            _timer.AutoReset = true;
        }

        public Task StartAsync(CancellationToken token)
        {
            _timer.Start();

            token.Register(() =>
            {
                _timer.Stop();
                _timer.Dispose();
                Console.WriteLine($"{Name} transmitter stopped.");
            });

            return Task.CompletedTask;
        }

        private void OnTimedEvent(object? sender, ElapsedEventArgs e)
        {
            var word = new ArincWord
            {
                Label = _label,
                SDI = 0,
                Data = _random.Next(0, 0x1FFFFF),
                SSM = 1,
                Parity = true
            };

            uint encoded = _encoder.Encode(word);
            _bus.Transmit(Name, encoded);
            _udpSender?.Send(encoded);
            _signalRClient?.SendWordAsync(Name, encoded);            
        }
    }
}
