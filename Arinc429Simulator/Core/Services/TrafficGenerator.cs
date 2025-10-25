using Core.Interfaces;
using Core.Models;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Core.Services
{
    public class TrafficGenerator : ITrafficGenerator
    {
        private readonly IEncoder _encoder;
        private readonly IDecoder _decoder;
        private readonly Random _random = new();

        public TrafficGenerator(IEncoder encoder, IDecoder decoder)
        {
            _encoder = encoder;
            _decoder = decoder;
        }

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            Console.WriteLine("Starting ARINC 429 traffic simulation...\n");

            while (!cancellationToken.IsCancellationRequested)
            {
                var word = GenerateRandomWord();
                uint encoded = _encoder.Encode(word);
                var decoded = _decoder.Decode(encoded);

                Console.WriteLine($"TX: 0x{encoded:X8} | Decoded: {decoded}");

                await Task.Delay(500, cancellationToken); // Simulate 2Hz traffic
            }
        }

        private ArincWord GenerateRandomWord()
        {
            return new ArincWord
            {
                Label = (byte)_random.Next(0x00, 0xFF),
                SDI = (byte)_random.Next(0, 4),
                Data = _random.Next(0, 0x1FFFFF),
                SSM = (byte)_random.Next(0, 4),
                Parity = _random.Next(0, 2) == 1
            };
        }
    }
}
